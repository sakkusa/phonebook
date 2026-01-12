token:eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjMiLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoibWFtYSIsImV4cCI6MTc2NTcxNzE4NSwiaXNzIjoiUGhvbmVib29rQXBwIiwiYXVkIjoiVXNlcnMifQ.V0vdn-iaT9l3Oa66jdFuL-34Ptm0jc-gktRkCZwPoFI}
http://localhost:5000/api/auth/register
{
  "username": "ekaterina",
  "password": "123456"
}
http://localhost:5000/api/auth/login
http://localhost:5000/api/contact/search
{
  "query": "Мама"
}
http://localhost:5000/api/auth/changepassword
{
  "oldPassword": "123456",
  "newPassword": "654321"
}
http://localhost:5000/api/requesthistory
http://localhost:5000/api/contact
{
  "name": "Иван Петров",
  "phone": "+79991112233",
  "email": "ivan@example.com",
  "address": "Томск, ул. Ленина, д. 10"
}