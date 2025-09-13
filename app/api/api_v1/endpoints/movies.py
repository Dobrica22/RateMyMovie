from fastapi import APIRouter, Depends, HTTPException
from typing import List
from sqlalchemy.orm import Session

from .... import schemas
from ....database import get_db
from ....services import movie_service

router = APIRouter()

@router.post("/movies/", response_model=schemas.Movie, status_code=201)
def create_movie(movie: schemas.MovieCreate, db: Session = Depends(get_db)):
    """
    Add a new movie to the database.
    """
    return movie_service.create_movie(db=db, movie=movie)

@router.get("/movies/", response_model=List[schemas.Movie])
def read_movies(skip: int = 0, limit: int = 100, db: Session = Depends(get_db)):
    """
    Retrieve a list of all movies with their average ratings and review counts.
    """
    movies = movie_service.get_movies(db, skip=skip, limit=limit)
    result = []
    
    for movie in movies:
        # Get movie with reviews to include average rating and count
        movie_with_reviews = movie_service.get_movie_with_reviews(db, movie.id)
        if movie_with_reviews:
            result.append(movie_with_reviews)
    
    return result

@router.get("/movies/{movie_id}", response_model=schemas.MovieWithReviews)
def read_movie(movie_id: int, db: Session = Depends(get_db)):
    """
    Get a specific movie by ID with all its reviews.
    """
    movie = movie_service.get_movie(db, movie_id=movie_id)
    if not movie:
        raise HTTPException(status_code=404, detail="Movie not found")
    
    # Get movie with reviews
    movie_with_reviews = movie_service.get_movie_with_reviews(db, movie_id)
    if not movie_with_reviews:
        movie_with_reviews = {**{c.name: getattr(movie, c.name) for c in movie.__table__.columns}, 'average_rating': None, 'review_count': 0}
    
    # Get all reviews for this movie
    reviews = movie_service.get_reviews_for_movie(db, movie_id=movie_id)
    
    return {**movie_with_reviews, "reviews": reviews}

@router.put("/movies/{movie_id}", response_model=schemas.Movie)
def update_movie(
    movie_id: int, 
    movie: schemas.MovieUpdate, 
    db: Session = Depends(get_db)
):
    """
    Update a movie's information.
    """
    db_movie = movie_service.update_movie(db=db, movie_id=movie_id, movie=movie)
    if db_movie is None:
        raise HTTPException(status_code=404, detail="Movie not found")
    return db_movie

@router.delete("/movies/{movie_id}", status_code=204)
def delete_movie(movie_id: int, db: Session = Depends(get_db)):
    """
    Delete a movie and all its reviews.
    """
    success = movie_service.delete_movie(db=db, movie_id=movie_id)
    if not success:
        raise HTTPException(status_code=404, detail="Movie not found")
    return {"ok": True}

@router.post("/movies/{movie_id}/reviews/", response_model=schemas.Review, status_code=201)
def create_review(
    movie_id: int, 
    review: schemas.ReviewCreate, 
    db: Session = Depends(get_db)
):
    """
    Add a review for a specific movie.
    """
    # Check if movie exists
    movie = movie_service.get_movie(db, movie_id=movie_id)
    if not movie:
        raise HTTPException(status_code=404, detail="Movie not found")
    
    return movie_service.create_review(db=db, movie_id=movie_id, review=review)

@router.get("/movies/{movie_id}/reviews/", response_model=List[schemas.Review])
def read_reviews(
    movie_id: int, 
    skip: int = 0, 
    limit: int = 100, 
    db: Session = Depends(get_db)
):
    """
    Get all reviews for a specific movie.
    """
    # Check if movie exists
    movie = movie_service.get_movie(db, movie_id=movie_id)
    if not movie:
        raise HTTPException(status_code=404, detail="Movie not found")
    
    return movie_service.get_reviews_for_movie(
        db=db, 
        movie_id=movie_id, 
        skip=skip, 
        limit=limit
    )
