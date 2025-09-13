from pydantic import BaseModel, Field, validator
from typing import Optional, List
from datetime import datetime

class MovieBase(BaseModel):
    title: str
    director: Optional[str] = None
    release_year: Optional[int] = None
    genre: Optional[str] = None

class MovieCreate(MovieBase):
    pass

class MovieUpdate(MovieBase):
    title: Optional[str] = None

class MovieInDBBase(MovieBase):
    id: int
    created_at: datetime
    
    class Config:
        from_attributes = True

class Movie(MovieInDBBase):
    average_rating: Optional[float] = None
    review_count: int = 0

class MovieWithReviews(Movie):
    reviews: List['Review'] = []

class ReviewBase(BaseModel):
    rating: float = Field(..., ge=1, le=5, description="Rating must be between 1 and 5")
    review_text: Optional[str] = None

class ReviewCreate(ReviewBase):
    pass

class Review(ReviewBase):
    id: int
    movie_id: int
    created_at: datetime
    
    class Config:
        from_attributes = True

# Update forward refs for proper model validation
MovieWithReviews.update_forward_refs()
