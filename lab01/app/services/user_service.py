from app.repositories.user_repository import UserRepository

class UserService:
    def __init__(self, repository: UserRepository):
        self.repository = repository

    def register(self, data: dict):
        # Проверка уникальности email выполняется до сохранения.
        existing = [u for u in self.repository.list() if u.email.lower() == data["email"].lower()]
        if existing:
            raise ValueError("Пользователь с таким email уже существует")
        return self.repository.create(data)
