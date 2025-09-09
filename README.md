Features

Autentikacija: OAuth2 Bearer JWT

posts.read → GET

posts.write → POST/PUT/DELETE

CRUD operacije za postove

Keširanje u memoriji (IMemoryCache)

Transakcije za POST/PUT/DELETE

PostgreSQL baza (Npgsql)

Swagger/OpenAPI dokumentacija

Endpoints
1. Create Post

POST /api/posts
Scope: posts.write

Request:

{
  "title": "My Post",
  "body": "This is the content"
}


Response: 201 Created

{
  "id": "uuid",
  "title": "My Post",
  "body": "This is the content",
  "createdAt": "2025-09-09T12:00:00Z"
}

2. Get Post

GET /api/posts/{id}
Scope: posts.read

Response: 200 OK

{
  "id": "uuid",
  "title": "My Post",
  "body": "This is the content",
  "createdAt": "2025-09-09T12:00:00Z",
  "updatedAt": null,
  "deletedAt": null
}

3. Get Posts (paged)

GET /api/posts?page=1&pageSize=20
Scope: posts.read

Optional filters:

title

from

to

Response: 200 OK

[
  { "id": "uuid1", "title": "Post 1", "body": "...", "createdAt": "..."},
  { "id": "uuid2", "title": "Post 2", "body": "...", "createdAt": "..."}
]

4. Update Post

PUT /api/posts/{id}
Scope: posts.write

Request:

{
  "title": "Updated Title",
  "body": "Updated content"
}


Response: 200 OK
Keš za post:{id} i liste stranica se invalidira.

5. Delete Post

DELETE /api/posts/{id}
Scope: posts.write

Response: 204 No Content
Logičko brisanje (deletedAt) i keš invalidacija.

Database Setup (PostgreSQL)
CREATE DATABASE my_db;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

CREATE TABLE posts (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    title TEXT NOT NULL,
    body TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ,
    deleted_at TIMESTAMPTZ
);

CREATE INDEX idx_posts_created_at ON posts(created_at);
CREATE INDEX idx_posts_title ON posts(title);


Connection string (.NET 9):

"Host=localhost;Port=5432;Database=my_db;Username=postgres;Password=root;"

Caching

post:{id} → kešira pojedinačne postove

posts_page{page}_size{pageSize} → kešira liste postova

Ručna invalidacija na PUT/DELETE

Notes

.NET 9, klasični kontroleri

Swagger/OpenAPI dostupno na /swagger

SQL upiti parametrizirani radi sigurnosti
