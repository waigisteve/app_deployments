import React, { useEffect, useState } from 'react';
import { GoogleOAuthProvider, GoogleLogin } from '@react-oauth/google';
import { FacebookShareButton, TwitterShareButton } from 'react-share';
import './dashboard.css';

const breakfastFoods = [
  { name: 'Oatmeal', img: 'https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=80&q=80' },
  { name: 'Eggs', img: 'https://images.unsplash.com/photo-1519864600265-abb23847ef2c?auto=format&fit=crop&w=80&q=80' },
  { name: 'Pancakes', img: 'https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=80&q=80' },
  { name: 'Smoothie', img: 'https://images.unsplash.com/photo-1464306076886-debede6b400b?auto=format&fit=crop&w=80&q=80' },
  { name: 'Toast', img: 'https://images.unsplash.com/photo-1519864600265-abb23847ef2c?auto=format&fit=crop&w=80&q=80' }
];
const lunchFoods = [
  { name: 'Chicken Salad', img: 'https://images.unsplash.com/photo-1519864600265-abb23847ef2c?auto=format&fit=crop&w=80&q=80' },
  { name: 'Sandwich', img: 'https://images.unsplash.com/photo-1464306076886-debede6b400b?auto=format&fit=crop&w=80&q=80' },
  { name: 'Soup', img: 'https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=80&q=80' },
  { name: 'Sushi', img: 'https://images.unsplash.com/photo-1464306076886-debede6b400b?auto=format&fit=crop&w=80&q=80' },
  { name: 'Burger', img: 'https://images.unsplash.com/photo-1519864600265-abb23847ef2c?auto=format&fit=crop&w=80&q=80' }
];
const dinnerFoods = [
  { name: 'Steak', img: 'https://images.unsplash.com/photo-1464306076886-debede6b400b?auto=format&fit=crop&w=80&q=80' },
  { name: 'Pasta', img: 'https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=80&q=80' },
  { name: 'Grilled Fish', img: 'https://images.unsplash.com/photo-1519864600265-abb23847ef2c?auto=format&fit=crop&w=80&q=80' },
  { name: 'Tacos', img: 'https://images.unsplash.com/photo-1464306076886-debede6b400b?auto=format&fit=crop&w=80&q=80' },
  { name: 'Pizza', img: 'https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=80&q=80' }
];
const desserts = [
  { name: 'Ice Cream', img: 'https://images.unsplash.com/photo-1464306076886-debede6b400b?auto=format&fit=crop&w=80&q=80' },
  { name: 'Cake', img: 'https://images.unsplash.com/photo-1519864600265-abb23847ef2c?auto=format&fit=crop&w=80&q=80' },
  { name: 'Fruit Salad', img: 'https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=80&q=80' },
  { name: 'Brownie', img: 'https://images.unsplash.com/photo-1464306076886-debede6b400b?auto=format&fit=crop&w=80&q=80' },
  { name: 'Yogurt Parfait', img: 'https://images.unsplash.com/photo-1519864600265-abb23847ef2c?auto=format&fit=crop&w=80&q=80' }
];

function App() {
  const [mealPlans, setMealPlans] = useState([]);
  const [loggedIn, setLoggedIn] = useState(false);
  const [selectedBreakfast, setSelectedBreakfast] = useState([]);
  const [selectedLunch, setSelectedLunch] = useState([]);
  const [selectedDinner, setSelectedDinner] = useState([]);
  const [selectedDessert, setSelectedDessert] = useState([]);
  const [dashboardPlan, setDashboardPlan] = useState([]);

  useEffect(() => {
    fetch('http://localhost:5000/api/mealplans')
      .then(res => res.json())
      .then(data => setMealPlans(data));
  }, []);

  const handleLogin = (credentialResponse) => {
    setLoggedIn(true);
  };

  const handleAddToPlan = () => {
    const newPlan = {
      breakfast: selectedBreakfast,
      lunch: selectedLunch,
      dinner: selectedDinner,
      dessert: selectedDessert
    };
    setDashboardPlan([...dashboardPlan, newPlan]);
    setSelectedBreakfast([]);
    setSelectedLunch([]);
    setSelectedDinner([]);
    setSelectedDessert([]);
  };

  const getFoodImage = (foodName, foodList) => {
    const found = foodList.find(f => f.name === foodName);
    return found ? found.img : '';
  };

  return (
    <GoogleOAuthProvider clientId={process.env.REACT_APP_GOOGLE_CLIENT_ID || 'your_google_client_id'}>
      <div className="dashboard-container">
        <h1 className="dashboard-header">Meal Planner Dashboard</h1>
        {!loggedIn && (
          <GoogleLogin
            onSuccess={handleLogin}
            onError={() => {
              alert('Login Failed');
            }}
          />
        )}
        {loggedIn && (
          <div className="dashboard">
            <div className="food-selectors">
              <div className="food-category">
                <span className="category-label">Breakfast</span>
                <select multiple className="gold-select" value={selectedBreakfast} onChange={e => {
                  const options = Array.from(e.target.selectedOptions).map(opt => opt.value);
                  setSelectedBreakfast(options);
                }}>
                  {breakfastFoods.map(food => (
                    <option key={food.name} value={food.name}>{food.name}</option>
                  ))}
                </select>
                <div className="menu-tab">
                  {selectedBreakfast.map(food => (
                    <div key={food} className="menu-item">
                      <img src={getFoodImage(food, breakfastFoods)} alt={food} className="menu-img" />
                      <span>{food}</span>
                    </div>
                  ))}
                </div>
              </div>
              <div className="food-category">
                <span className="category-label">Lunch</span>
                <select multiple className="gold-select" value={selectedLunch} onChange={e => {
                  const options = Array.from(e.target.selectedOptions).map(opt => opt.value);
                  setSelectedLunch(options);
                }}>
                  {lunchFoods.map(food => (
                    <option key={food.name} value={food.name}>{food.name}</option>
                  ))}
                </select>
                <div className="menu-tab">
                  {selectedLunch.map(food => (
                    <div key={food} className="menu-item">
                      <img src={getFoodImage(food, lunchFoods)} alt={food} className="menu-img" />
                      <span>{food}</span>
                    </div>
                  ))}
                </div>
              </div>
              <div className="food-category">
                <span className="category-label">Dinner</span>
                <select multiple className="gold-select" value={selectedDinner} onChange={e => {
                  const options = Array.from(e.target.selectedOptions).map(opt => opt.value);
                  setSelectedDinner(options);
                }}>
                  {dinnerFoods.map(food => (
                    <option key={food.name} value={food.name}>{food.name}</option>
                  ))}
                </select>
                <div className="menu-tab">
                  {selectedDinner.map(food => (
                    <div key={food} className="menu-item">
                      <img src={getFoodImage(food, dinnerFoods)} alt={food} className="menu-img" />
                      <span>{food}</span>
                    </div>
                  ))}
                </div>
              </div>
              <div className="food-category">
                <span className="category-label">Dessert</span>
                <select multiple className="gold-select" value={selectedDessert} onChange={e => {
                  const options = Array.from(e.target.selectedOptions).map(opt => opt.value);
                  setSelectedDessert(options);
                }}>
                  {desserts.map(food => (
                    <option key={food.name} value={food.name}>{food.name}</option>
                  ))}
                </select>
                <div className="menu-tab">
                  {selectedDessert.map(food => (
                    <div key={food} className="menu-item">
                      <img src={getFoodImage(food, desserts)} alt={food} className="menu-img" />
                      <span>{food}</span>
                    </div>
                  ))}
                </div>
              </div>
              <button onClick={handleAddToPlan} className="add-plan-btn">Add to Meal Plan</button>
            </div>
            <div className="dashboard-plans">
              <h2>Your Custom Meal Plans</h2>
              <ul>
                {dashboardPlan.map((plan, idx) => (
                  <li key={idx}>
                    <div className="plan-images">
                      {plan.breakfast.map(food => <img key={food} src={getFoodImage(food, breakfastFoods)} alt={food} className="food-img" />)}
                      {plan.lunch.map(food => <img key={food} src={getFoodImage(food, lunchFoods)} alt={food} className="food-img" />)}
                      {plan.dinner.map(food => <img key={food} src={getFoodImage(food, dinnerFoods)} alt={food} className="food-img" />)}
                      {plan.dessert.map(food => <img key={food} src={getFoodImage(food, desserts)} alt={food} className="food-img" />)}
                    </div>
                    <strong>Breakfast:</strong> {plan.breakfast.join(', ') || 'None'} | <strong>Lunch:</strong> {plan.lunch.join(', ') || 'None'} | <strong>Dinner:</strong> {plan.dinner.join(', ') || 'None'} | <strong>Dessert:</strong> {plan.dessert.join(', ') || 'None'}
                    <FacebookShareButton url={window.location.href} quote={`Meal Plan: ${plan.breakfast.join(', ')}, ${plan.lunch.join(', ')}, ${plan.dinner.join(', ')}, ${plan.dessert.join(', ')}`}>
                      Share on Facebook
                    </FacebookShareButton>
                    <TwitterShareButton url={window.location.href} title={`Meal Plan: ${plan.breakfast.join(', ')}, ${plan.lunch.join(', ')}, ${plan.dinner.join(', ')}, ${plan.dessert.join(', ')}`}>
                      Share on Twitter
                    </TwitterShareButton>
                  </li>
                ))}
              </ul>
            </div>
            <div className="api-meal-plans">
              <h2>API Meal Plans</h2>
              <ul>
                {mealPlans.map(plan => (
                  <li key={plan.id}>
                    <div className="plan-images">
                      {plan.meals.map((meal, i) => {
                        let img = getFoodImage(meal, breakfastFoods) || getFoodImage(meal, lunchFoods) || getFoodImage(meal, dinnerFoods) || getFoodImage(meal, desserts);
                        return img ? <img key={i} src={img} alt={meal} className="food-img" /> : null;
                      })}
                    </div>
                    {plan.title}: {plan.meals.join(', ')}
                    <FacebookShareButton url={window.location.href} quote={plan.title}>
                      Share on Facebook
                    </FacebookShareButton>
                    <TwitterShareButton url={window.location.href} title={plan.title}>
                      Share on Twitter
                    </TwitterShareButton>
                  </li>
                ))}
              </ul>
            </div>
          </div>
        )}
      </div>
    </GoogleOAuthProvider>
  );
}

export default App;
