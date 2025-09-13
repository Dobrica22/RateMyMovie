# Movie Tracker API

A FastAPI-based backend application for tracking movies you've watched, allowing you to rate and review them.

## Features

- Add new movies with details like title, director, release year, and genre
- Rate movies on a scale of 1-5
- Write and store reviews for movies
- View all movies with their average ratings
- Get detailed information about a specific movie including all its reviews

## Prerequisites

- Python 3.8+
- pip (Python package installer)

## Installation

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd movie_tracker
   ```

2. Create a virtual environment (recommended):
   ```bash
   python -m venv venv
   source venv/bin/activate  # On Windows: .\venv\Scripts\activate
   ```

3. Install the required packages:
   ```bash
   pip install -r requirements.txt
   ```

## Running the Application

1. Start the FastAPI development server:
   ```bash
   uvicorn app.main:app --reload
   ```

2. The application will be available at `http://127.0.0.1:8000`

3. Access the interactive API documentation at:
   - Swagger UI: `http://127.0.0.1:8000/docs`
   - ReDoc: `http://127.0.0.1:8000/redoc`

## API Endpoints

- `POST /api/v1/movies/` - Add a new movie
- `GET /api/v1/movies/` - List all movies with average ratings
- `GET /api/v1/movies/{movie_id}` - Get a specific movie with all its reviews
- `PUT /api/v1/movies/{movie_id}` - Update a movie's information
- `DELETE /api/v1/movies/{movie_id}` - Delete a movie and its reviews
- `POST /api/v1/movies/{movie_id}/reviews/` - Add a review for a movie
- `GET /api/v1/movies/{movie_id}/reviews/` - Get all reviews for a specific movie

## Database

The application uses SQLite by default, which is great for development. For production, you might want to switch to a more robust database like PostgreSQL.

## Project Structure

```
movie_tracker/
├── app/
│   ├── api/
│   │   └── api_v1/
│   │       ├── api.py
│   │       └── endpoints/
│   │           └── movies.py
│   ├── models/
│   │   └── models.py
│   ├── schemas/
│   │   └── movie.py
│   ├── services/
│   │   └── movie_service.py
│   ├── database.py
│   └── main.py
├── tests/
├── requirements.txt
└── README.md
```

## Testing

To run tests (you'll need to add test files in the `tests/` directory):

```bash
pytest
```

## Deployment

For production deployment, consider using:
- Gunicorn with Uvicorn workers
- A production-grade database like PostgreSQL
- Environment variables for configuration
- Proper security measures (HTTPS, CORS, etc.)

## License

This project is open source and available under the [MIT License](LICENSE).
