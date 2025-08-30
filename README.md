<<<<<<< HEAD
# Meal Planner Web App

A modern meal-planning dashboard built with React and Node.js. Includes Google OAuth login, social sharing, and a customizable menu UI.

## Features
- Google OAuth authentication
- Dashboard with food category selectors (Breakfast, Lunch, Dinner, Dessert)
- Multi-select for meal combinations
- Images for each food item
- Social sharing (Facebook, Twitter)
- Responsive, modern UI

## Getting Started

### Prerequisites

# Meal Planner Web App

A modern meal-planning dashboard built with React and Node.js. Includes Google OAuth login, social sharing, and a customizable menu UI.

## Features

- Google OAuth authentication
- Dashboard with food category selectors (Breakfast, Lunch, Dinner, Dessert)
- Multi-select for meal combinations
- Images for each food item
- Social sharing (Facebook, Twitter)
- Responsive, modern UI

## Getting Started

### Prerequisites

- Node.js (v18 or later recommended)
- npm

### Installation

1. **Clone the repository:**

   ```sh
   git clone https://github.com/YOUR_GITHUB_USERNAME/Meal_planner.git
   cd Meal_planner
   ```

2. **Install backend dependencies:**

   ```sh
   cd backend
   npm install
   ```

3. **Install frontend dependencies:**

   ```sh
   cd ../frontend/package
   npm install
   ```

### Environment Variables

#### Backend (`backend/.env`)

```env
SESSION_SECRET=your_session_secret
GOOGLE_CLIENT_ID=your_google_client_id
GOOGLE_CLIENT_SECRET=your_google_client_secret
GOOGLE_CALLBACK_URL=http://localhost:5000/auth/google/callback
```

#### Frontend (`frontend/package/.env`)

```env
REACT_APP_GOOGLE_CLIENT_ID=your_google_client_id
```

> **Note:** You must create OAuth credentials in the [Google Cloud Console](https://console.cloud.google.com/) and use your client ID and secret.

### Running Locally

1. **Start the backend:**

   ```sh
   cd backend
   npm start
   ```

2. **Start the frontend:**

   ```sh
   cd ../frontend/package
   npm start
   ```

3. Open [http://localhost:3000](http://localhost:3000) in your browser.

## Deployment

- Fork this repository on GitHub.
- Set up your own OAuth credentials and environment variables.
- Deploy the backend and frontend to your preferred platform (e.g., Vercel, Heroku, Netlify).

## Contributing

Pull requests are welcome! For major changes, please open an issue first to discuss what you would like to change.

## Sample Output

After deployment, your dashboard will look like this:

![Meal Planner Dashboard Sample](docs/sample-dashboard.png)

You can select multiple items for each meal, view images, and share your custom plans on social media.

## License

MIT
=======
# app_deployments
app design and deploy
>>>>>>> 96af0f95c002f41d35d70185ae7ae81d697a4c4c
