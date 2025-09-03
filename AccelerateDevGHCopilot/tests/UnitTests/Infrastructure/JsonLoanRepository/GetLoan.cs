using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Library.ApplicationCore.Entities;
using Xunit;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests
{
    public class GetLoanTest
    {
        private readonly JsonLoanRepository _jsonLoanRepository;
        private readonly IConfiguration _configuration;
        private readonly JsonData _jsonData;

        public GetLoanTest()
        {
            // Loads configuration and initializes JsonLoanRepository for integration-style test
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
            _jsonData = new JsonData(_configuration);
            _jsonLoanRepository = new JsonLoanRepository(_jsonData);
        }

        [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns loan when loan ID is found")]
        public async Task GetLoan_ReturnsLoanWhenLoanIdIsFound()
        {
            // Arrange
            var loanId = 1; // Use a loan ID that exists in the Loans.json file

            // Act
            var actualLoan = await _jsonLoanRepository.GetLoan(loanId);

            // Assert
            Xunit.Assert.NotNull(actualLoan);
            Xunit.Assert.Equal(loanId, actualLoan?.Id);
        }
    }
}



