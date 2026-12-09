from sqlalchemy.orm import Session
from app.models import User

class UserRepository:
    def __init__(self, db: Session):
        self.db = db

    def list(self):
        return self.db.query(User).order_by(User.id).all()

    def get(self, user_id: int):
        return self.db.get(User, user_id)

    def create(self, data: dict):
        user = User(**data)
        self.db.add(user)
        self.db.commit()
        self.db.refresh(user)
        return user
