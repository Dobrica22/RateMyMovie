from sqlalchemy.orm import Session
from sqlalchemy import func
from .. import models, schemas

def get_movie(db: Session, movie_id: int):
    return db.query(models.Movie).filter(models.Movie.id == movie_id).first()

def get_movies(db: Session, skip: int = 0, limit: int = 100):
    return db.query(models.Movie).offset(skip).limit(limit).all()

def create_movie(db: Session, movie: schemas.MovieCreate):
    db_movie = models.Movie(**movie.dict())
    db.add(db_movie)
    db.commit()
    db.refresh(db_movie)
    return db_movie

def update_movie(db: Session, movie_id: int, movie: schemas.MovieUpdate):
    db_movie = db.query(models.Movie).filter(models.Movie.id == movie_id).first()
    if not db_movie:
        return None
    
    update_data = movie.dict(exclude_unset=True)
    for field, value in update_data.items():
        setattr(db_movie, field, value)
    
    db.add(db_movie)
    db.commit()
    db.refresh(db_movie)
    return db_movie

def delete_movie(db: Session, movie_id: int):
    db_movie = db.query(models.Movie).filter(models.Movie.id == movie_id).first()
    if db_movie:
        db.delete(db_movie)
        db.commit()
        return True
    return False

def create_review(db: Session, movie_id: int, review: schemas.ReviewCreate):
    db_review = models.Review(movie_id=movie_id, **review.dict())
    db.add(db_review)
    db.commit()
    db.refresh(db_review)
    return db_review

def get_reviews_for_movie(db: Session, movie_id: int, skip: int = 0, limit: int = 100):
    return db.query(models.Review).filter(
        models.Review.movie_id == movie_id
    ).offset(skip).limit(limit).all()

def get_movie_with_reviews(db: Session, movie_id: int):
    movie = db.query(models.Movie).filter(models.Movie.id == movie_id).first()
    if not movie:
        return None
    
    # Calculate average rating
    avg_rating = db.query(
        func.avg(models.Review.rating)
    ).filter(
        models.Review.movie_id == movie_id
    ).scalar()
    
    # Get review count
    review_count = db.query(models.Review).filter(
        models.Review.movie_id == movie_id
    ).count()
    
    # Convert to dict and add calculated fields
    movie_dict = {c.name: getattr(movie, c.name) for c in movie.__table__.columns}
    movie_dict['average_rating'] = float(avg_rating) if avg_rating else None
    movie_dict['review_count'] = review_count
    
    return movie_dict
