using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

namespace Library.UnitTests.ApplicationCore.PatronServiceTests
{
    [TestClass]
    public class RenewMembershipTest
    {
    private IPatronRepository? _mockPatronRepository;
    private PatronService? _patronService;

        [TestInitialize]
        public void Setup()
        {
            _mockPatronRepository = Substitute.For<IPatronRepository>();
            _patronService = new PatronService(_mockPatronRepository);
        }

        [TestMethod]
        [TestCategory("PatronService.RenewMembership: Renews the membership successfully without loans")]
        public async Task RenewMembership_RenewsMembershipSuccessfully()
        {
            // Arrange
            var patron = PatronFactory.CreateCurrentPatron();
            var membershipEnd = patron.MembershipEnd;
            var patronId = patron.Id;
            _mockPatronRepository!.GetPatron(patronId).Returns(patron);

            // Act
            var renewalStatus = await _patronService!.RenewMembership(patronId);

            // Assert
            Assert.AreEqual(MembershipRenewalStatus.Success, renewalStatus);
            Assert.AreEqual(membershipEnd.AddYears(1), patron.MembershipEnd);
        }

        [TestMethod]
        [TestCategory("PatronService.RenewMembership: Renews the membership successfully with expired membership")]
        public async Task RenewMembership_RenewsMembershipSuccessfullyWithExpiredMembership()
        {
            // Arrange
            var patron = PatronFactory.CreateExpiredPatron();
            var membershipEnd = patron.MembershipEnd;
            var patronId = patron.Id;
            _mockPatronRepository!.GetPatron(patronId).Returns(patron);

            // Act
            MembershipRenewalStatus renewalStatus = await _patronService!.RenewMembership(patronId);

            // Assert
            Assert.AreEqual(MembershipRenewalStatus.Success, renewalStatus);
            Assert.AreEqual(membershipEnd.AddYears(1), patron.MembershipEnd);
        }

        [TestMethod]
        [TestCategory("PatronService.RenewMembership: Renews the membership successfully with returned loans")]
        public async Task RenewMembership_RenewsMembershipSuccessfullyWithReturnedLoans()
        {
            // Arrange
            var membershipEnd = DateTime.Now.AddDays(1);
            var patron = PatronFactory.CreateCurrentPatron();
            patron.MembershipEnd = membershipEnd;
            var patronId = patron.Id;
            patron.Loans = new List<Loan> {
                LoanFactory.CreateReturnedLoanForPatron(patron)
            };
            _mockPatronRepository!.GetPatron(patronId).Returns(patron);

            // Act
            MembershipRenewalStatus renewalStatus = await _patronService!.RenewMembership(patronId);

            // Assert
            Assert.AreEqual(MembershipRenewalStatus.Success, renewalStatus);
            Assert.AreEqual(membershipEnd.AddYears(1), patron.MembershipEnd);
        }

        [TestMethod]
        [TestCategory("PatronService.RenewMembership: Renews the membership successfully with current loans")]
        public async Task RenewMembership_RenewsMembershipSuccessfullyWithCurrentLoans()
        {
            // Arrange
            var membershipEnd = DateTime.Now.AddDays(1);
            var patron = PatronFactory.CreateCurrentPatron();
            patron.MembershipEnd = membershipEnd;
            var patronId = patron.Id;
            patron.Loans = new List<Loan> {
                LoanFactory.CreateCurrentLoanForPatron(patron)
            };
            _mockPatronRepository!.GetPatron(patronId).Returns(patron);

            // Act
            MembershipRenewalStatus renewalStatus = await _patronService!.RenewMembership(patronId);

            // Assert
            Assert.AreEqual(MembershipRenewalStatus.Success, renewalStatus);
            Assert.AreEqual(membershipEnd.AddYears(1), patron.MembershipEnd);
        }

        [TestMethod]
        [TestCategory("PatronService.RenewMembership: Returns PatronNotFound if patron is not found")]
        public async Task RenewMembership_ReturnsPatronNotFound()
        {
            // Arrange
            var patronId = 42;
            _mockPatronRepository!.GetPatron(patronId).Returns((Patron?)null);

            // Act
            MembershipRenewalStatus renewalStatus = await _patronService!.RenewMembership(patronId);

            // Assert
            Assert.AreEqual(MembershipRenewalStatus.PatronNotFound, renewalStatus);
        }

        [TestMethod]
        [TestCategory("PatronService.RenewMembership: Returns TooEarlyToRenew if renewal is not allowed yet")]
        public async Task RenewMembership_ReturnsTooEarlyToRenew()
        {
            // Arrange
            var patron = PatronFactory.CreateTooEarlyToRenewPatron();
            var patronId = patron.Id;
            _mockPatronRepository!.GetPatron(patronId).Returns(patron);

            // Act
            MembershipRenewalStatus renewalStatus = await _patronService!.RenewMembership(patronId);

            // Assert
            Assert.AreEqual(MembershipRenewalStatus.TooEarlyToRenew, renewalStatus);
        }

        [TestMethod]
        [TestCategory("PatronService.RenewMembership: Returns LoanNotReturned if patron has overdue loans")]
        public async Task RenewMembership_ReturnsLoanNotReturned()
        {
            // Arrange
            var patron = PatronFactory.CreateCurrentPatron();
            var patronId = patron.Id;
            patron.Loans = new List<Loan> {
                LoanFactory.CreateExpiredLoanForPatron(patron)
            };
            _mockPatronRepository!.GetPatron(patronId).Returns(patron);

            // Act
            MembershipRenewalStatus renewalStatus = await _patronService!.RenewMembership(patronId);

            // Assert
            Assert.AreEqual(MembershipRenewalStatus.LoanNotReturned, renewalStatus);
        }
    }
}