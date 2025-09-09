Core-Net-Project/
│
├── Controllers/
│   ├── AuthController.cs
│   └── PostsController.cs
├── Middleware/
│   └── OAuthMiddleware.cs
├── Model/
│   └── DTOs/
│       ├── AuthToken.cs
│       └── Post.cs
├── Properties/
│   └── launchSettings.json
├── Services/
│   ├── CoreNetService.cs
│   ├── ICoreNetServices.cs
│   ├── IOAuthService.cs
│   └── OAuthService.cs
├── Core-Net-Project.csproj
├── Core-Net-Project.http
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── libman.json
├── .gitattributes
├── .gitignore
├── Core-Net-Project.sln
└── README.md
POST /api/posts
Autentikacija: zahtijeva autentifikovanog korisnika (Identity / OAuth)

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


Napomena: POST operacije su unutar transakcije; keš za post i liste stranica se invalidira.

Get Post

GET /api/posts/{id}
Autentikacija: zahtijeva autentifikovanog korisnika

Response: 200 OK

{
  "id": "uuid",
  "title": "My Post",
  "body": "This is the content",
  "createdAt": "2025-09-09T12:00:00Z",
  "updatedAt": null,
  "deletedAt": null
}

Get Posts (paged)

GET /api/posts?page=1&pageSize=20
Autentikacija: zahtijeva autentifikovanog korisnika

Optional filters:

title

from (datetime)

to (datetime)

Response: 200 OK

[
  { "id": "uuid1", "title": "Post 1", "body": "...", "createdAt": "..." },
  { "id": "uuid2", "title": "Post 2", "body": "...", "createdAt": "..." }
]


Napomena:

Default pageSize: 20

Max pageSize: 100

Update Post

PUT /api/posts/{id}
Autentikacija: zahtijeva autentifikovanog korisnika

Request:

{
  "title": "Updated Title",
  "body": "Updated content"
}


Response: 200 OK
Keš za post i liste stranica se invalidira. PUT operacije su unutar transakcije.

Delete Post

DELETE /api/posts/{id}
Autentikacija: zahtijeva autentifikovanog korisnika

Response: 204 No Content
Logičko brisanje (deletedAt) i keš invalidacija. DELETE operacije su unutar transakcije.

Autentikacija – ASP.NET Core Identity / OAuth

Koristi se Identity za korisničke račune i login.

OAuth token se generiše preko AuthController i koristi se za autorizaciju endpoint-a.

Pristup API endpoint-ima zahtijeva validan Identity / OAuth token.

Primjer zaglavlja za autorizaciju:

Authorization: Bearer <identity_token>

Caching

post:{id} → kešira pojedinačne postove

posts_page{page}_size{pageSize} → kešira liste postova

Ručna invalidacija na PUT/DELETE

Baza (PostgreSQL)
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

Host=localhost;Port=5432;Database=my_db;Username=postgres;Password=root;
