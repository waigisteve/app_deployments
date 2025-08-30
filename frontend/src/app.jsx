import React, { useEffect, useState } from 'react';
import { GoogleOAuthProvider, GoogleLogin } from '@react-oauth/google';
import { FacebookShareButton, TwitterShareButton } from 'react-share';

function App() {
  const [mealPlans, setMealPlans] = useState([]);
  const [loggedIn, setLoggedIn] = useState(false);

  useEffect(() => {
    fetch('http://localhost:5000/api/mealplans')
      .then(res => res.json())
      .then(data => setMealPlans(data));
  }, []);

  const handleLogin = (credentialResponse) => {
    // You would send credentialResponse.credential to backend for verification
    setLoggedIn(true);
  };

  return (
    <GoogleOAuthProvider clientId={process.env.REACT_APP_GOOGLE_CLIENT_ID || 'your_google_client_id'}>
      <div>
        <h1>Meal Planner</h1>
        {!loggedIn && (
          <GoogleLogin
            onSuccess={handleLogin}
            onError={() => {
              alert('Login Failed');
            }}
          />
        )}
        {loggedIn && (
          <>
            <ul>
              {mealPlans.map(plan => (
                <li key={plan.id}>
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
          </>
        )}
      </div>
    </GoogleOAuthProvider>
  );
}

export default App;