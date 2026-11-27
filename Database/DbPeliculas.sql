-- =====================================================================
-- Sistema de Reseñas de Películas - Script de base de datos (MySQL 8)
-- Crea la base, las tablas, el usuario de conexión y datos de prueba.
-- =====================================================================

SET NAMES utf8mb4;

DROP DATABASE IF EXISTS DbPeliculas;
CREATE DATABASE DbPeliculas CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE DbPeliculas;

-- ---------------------------------------------------------------------
-- Tablas
-- ---------------------------------------------------------------------
CREATE TABLE `user` (
  Id          INT          NOT NULL AUTO_INCREMENT,
  FirstName   VARCHAR(50)  NOT NULL,
  LastName    VARCHAR(50)  NOT NULL,
  Email       VARCHAR(100) NOT NULL,
  Password    VARCHAR(200) NOT NULL,           -- hash PBKDF2: iteraciones.sal.hash
  DateOfBirth DATE         NOT NULL,
  Telephone   VARCHAR(15)  NULL,
  Role        VARCHAR(20)  NOT NULL,           -- Moderador | Usuario
  IsActive    TINYINT(1)   NOT NULL DEFAULT 1,
  PRIMARY KEY (Id),
  UNIQUE KEY UK_User_Email (Email)
);

CREATE TABLE movie (
  Id          INT           NOT NULL AUTO_INCREMENT,
  Title       VARCHAR(100)  NOT NULL,
  Description VARCHAR(1000) NOT NULL,
  ReleaseDate DATE          NOT NULL,
  Length      VARCHAR(10)   NOT NULL,          -- formato "#h #m"
  Genre       VARCHAR(30)   NOT NULL,
  PRIMARY KEY (Id),
  UNIQUE KEY UK_Movie_Title (Title)
);

CREATE TABLE review (
  Id          INT           NOT NULL AUTO_INCREMENT,
  MovieId     INT           NULL,
  UserId      INT           NULL,
  Description VARCHAR(1000) NULL,
  Date        DATETIME      NOT NULL,
  Grade       FLOAT         NOT NULL,          -- de 1 a 10
  PRIMARY KEY (Id),
  CONSTRAINT FK_Review_Movie FOREIGN KEY (MovieId) REFERENCES movie(Id) ON DELETE SET NULL,
  CONSTRAINT FK_Review_User  FOREIGN KEY (UserId)  REFERENCES `user`(Id) ON DELETE SET NULL
);

CREATE TABLE comment (
  Id          INT          NOT NULL AUTO_INCREMENT,
  ReviewId    INT          NULL,
  UserId      INT          NULL,
  Description VARCHAR(500) NOT NULL,
  Date        DATETIME     NOT NULL,
  IsActive    TINYINT(1)   NOT NULL DEFAULT 1,
  PRIMARY KEY (Id),
  CONSTRAINT FK_Comment_Review FOREIGN KEY (ReviewId) REFERENCES review(Id) ON DELETE SET NULL,
  CONSTRAINT FK_Comment_User   FOREIGN KEY (UserId)   REFERENCES `user`(Id) ON DELETE SET NULL
);

-- Datos de la PERSONA. En qué películas participa se registra en movie_cast (reparto)
CREATE TABLE actor (
  Id          INT          NOT NULL AUTO_INCREMENT,
  FirstName   VARCHAR(100) NOT NULL,
  LastName    VARCHAR(100) NOT NULL,
  Email       VARCHAR(100) NOT NULL,
  DateOfBirth DATE         NOT NULL,
  IsActive    TINYINT(1)   NOT NULL DEFAULT 1,
  PRIMARY KEY (Id)
);

CREATE TABLE watchlist (
  Id        INT      NOT NULL AUTO_INCREMENT,
  UserId    INT      NOT NULL,
  MovieId   INT      NOT NULL,
  DateAdded DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (Id),
  UNIQUE KEY UK_Watchlist_User_Movie (UserId, MovieId),
  CONSTRAINT FK_Watchlist_User  FOREIGN KEY (UserId)  REFERENCES `user`(Id) ON DELETE CASCADE,
  CONSTRAINT FK_Watchlist_Movie FOREIGN KEY (MovieId) REFERENCES movie(Id)   ON DELETE CASCADE
);

-- Reparto: participación de un actor en una película (qué personaje hizo)
CREATE TABLE movie_cast (
  Id            INT          NOT NULL AUTO_INCREMENT,
  MovieId       INT          NOT NULL,
  ActorId       INT          NOT NULL,
  CharacterName VARCHAR(100) NOT NULL,           -- personaje
  CastRole      VARCHAR(20)  NOT NULL,           -- Principal | Secundario | Cameo
  CreditOrder   INT          NOT NULL,           -- orden en los créditos (mayor a 0)
  PRIMARY KEY (Id),
  UNIQUE KEY UK_MovieCast_Movie_Actor (MovieId, ActorId),
  UNIQUE KEY UK_MovieCast_Movie_CreditOrder (MovieId, CreditOrder),
  CONSTRAINT FK_MovieCast_Movie FOREIGN KEY (MovieId) REFERENCES movie(Id) ON DELETE CASCADE,
  CONSTRAINT FK_MovieCast_Actor FOREIGN KEY (ActorId) REFERENCES actor(Id) ON DELETE CASCADE
);

-- Premios y nominaciones de una película, o de un actor por una película
CREATE TABLE award (
  Id        INT          NOT NULL AUTO_INCREMENT,
  AwardName VARCHAR(100) NOT NULL,               -- Óscar, Globo de Oro, Palma de Oro...
  Category  VARCHAR(100) NOT NULL,               -- Mejor Película, Mejor Actor...
  Year      INT          NOT NULL,
  MovieId   INT          NOT NULL,
  ActorId   INT          NULL,                   -- obligatorio en categorías de actuación
  Result    VARCHAR(20)  NOT NULL,               -- Nominado | Ganador
  PRIMARY KEY (Id),
  CONSTRAINT FK_Award_Movie FOREIGN KEY (MovieId) REFERENCES movie(Id) ON DELETE CASCADE,
  CONSTRAINT FK_Award_Actor FOREIGN KEY (ActorId) REFERENCES actor(Id) ON DELETE CASCADE
);

-- Banda sonora: canciones que suenan en cada película y en qué minuto aparecen
CREATE TABLE soundtrack (
  Id               INT          NOT NULL AUTO_INCREMENT,
  MovieId          INT          NOT NULL,
  SongTitle        VARCHAR(150) NOT NULL,
  Artist           VARCHAR(100) NOT NULL,
  Composer         VARCHAR(100) NOT NULL,
  Duration         VARCHAR(10)  NOT NULL,         -- formato "m:ss"
  AppearanceMinute INT          NOT NULL,         -- minuto de la película en que suena
  TrackType        VARCHAR(20)  NOT NULL,         -- Original | Licenciada
  PRIMARY KEY (Id),
  UNIQUE KEY UK_Soundtrack_Movie_Song_Artist (MovieId, SongTitle, Artist),
  CONSTRAINT FK_Soundtrack_Movie FOREIGN KEY (MovieId) REFERENCES movie(Id) ON DELETE CASCADE
);

-- Cuentas para iniciar sesión en la API (JWT). Separada de `user`, como en la guía del docente
CREATE TABLE security (
  Id       INT          NOT NULL AUTO_INCREMENT,
  Login    VARCHAR(50)  NOT NULL,
  Password VARCHAR(200) NOT NULL,                -- hash PBKDF2: iteraciones.sal.hash
  Name     VARCHAR(100) NOT NULL,
  Role     VARCHAR(15)  NOT NULL,                -- Administrator | Consumer (enum RoleType)
  PRIMARY KEY (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Locaciones de rodaje: dónde se filmó cada película, en qué fechas y qué escenas
CREATE TABLE filming_location (
  Id                INT          NOT NULL AUTO_INCREMENT,
  MovieId           INT          NOT NULL,
  PlaceName         VARCHAR(150) NOT NULL,
  City              VARCHAR(100) NOT NULL,
  Country           VARCHAR(100) NOT NULL,
  LocationType      VARCHAR(20)  NOT NULL,        -- Estudio | Exterior
  ShootingStartDate DATE         NOT NULL,
  ShootingEndDate   DATE         NOT NULL,
  SceneDescription  VARCHAR(500) NOT NULL,        -- qué se grabó ahí
  PRIMARY KEY (Id),
  UNIQUE KEY UK_FilmingLocation_Movie_Place_City (MovieId, PlaceName, City),
  CONSTRAINT FK_FilmingLocation_Movie FOREIGN KEY (MovieId) REFERENCES movie(Id) ON DELETE CASCADE
);

-- ---------------------------------------------------------------------
-- Datos semilla (al menos un usuario por rol)
-- Contraseñas de prueba: moderador = Moderador.2026 | usuarios = Usuario.2026
-- ---------------------------------------------------------------------
INSERT INTO `user` (FirstName, LastName, Email, Password, DateOfBirth, Telephone, Role, IsActive) VALUES
('Ana',    'Rojas',   'ana.moderadora@peliculas.com', '10000.8vj/giGfKYYa7k/yLyTcfw==.J0BOf6t71iQuSB+u3YYN6UfS8amyAVnTKAJWq5pklFU=', '1990-04-12', '70011122', 'Moderador', 1),
('Carlos', 'Mendoza', 'carlos@mail.com', '10000.CB3clV+2Oda76lR8ejA72A==.aPFOsz8jy8+ybItayFnv60sb//9gk9WFkaf3FH735qE=', '1998-07-22', '70033344', 'Usuario',   1),
('Lucía',  'Vargas',  'lucia@mail.com', '10000.CB3clV+2Oda76lR8ejA72A==.aPFOsz8jy8+ybItayFnv60sb//9gk9WFkaf3FH735qE=', '2001-11-08', NULL,       'Usuario',   1),
('Pedro',  'Flores',  'pedro@mail.com', '10000.CB3clV+2Oda76lR8ejA72A==.aPFOsz8jy8+ybItayFnv60sb//9gk9WFkaf3FH735qE=', '1995-02-17', '70055566', 'Usuario',   0);

INSERT INTO movie (Title, Description, ReleaseDate, Length, Genre) VALUES
('El Padrino',          'La historia de la familia Corleone y su imperio criminal en Nueva York.', '1972-03-24', '2h 55m', 'Drama'),
('Toy Story',           'Los juguetes de Andy cobran vida cuando nadie los está mirando.',          '1995-11-22', '1h 21m', 'Animación'),
('Parásitos',           'Una familia pobre se infiltra poco a poco en la vida de una familia rica.', '2019-05-30', '2h 12m', 'Suspenso'),
('Estreno Próximo 2027','Película anunciada que todavía no se estrenó.',                             '2027-06-15', '2h 0m',  'Aventura');

INSERT INTO review (MovieId, UserId, Description, Date, Grade) VALUES
(1, 2, 'Una obra maestra, las actuaciones son impecables.', '2026-10-01 18:30:00', 10),
(2, 3, 'Divertida para toda la familia.',                  '2026-10-05 20:15:00', 8),
(3, 2, 'Muy buena, aunque el final es inquietante.',       '2026-10-10 21:00:00', 9);

INSERT INTO comment (ReviewId, UserId, Description, Date, IsActive) VALUES
(1, 3, 'Totalmente de acuerdo, un clásico.', '2026-10-02 10:00:00', 1);

INSERT INTO actor (Id, FirstName, LastName, Email, DateOfBirth, IsActive) VALUES
(1, 'Marlon', 'Brando', 'marlon.brando@hollywood.com', '1924-04-03', 1),
(2, 'Al',     'Pacino', 'al.pacino@hollywood.com',      '1940-04-25', 1),
(3, 'Tom',    'Hanks',  'tom.hanks@hollywood.com',       '1956-07-09', 1),
(4, 'Song',   'Kang-ho','song.kangho@cinema.kr',         '1967-01-17', 1);

INSERT INTO watchlist (Id, UserId, MovieId, DateAdded) VALUES
(1, 2, 1, '2026-10-20 14:00:00'),
(2, 2, 2, '2026-10-21 16:30:00'),
(3, 3, 3, '2026-10-22 19:15:00');

INSERT INTO movie_cast (Id, MovieId, ActorId, CharacterName, CastRole, CreditOrder) VALUES
(1, 1, 1, 'Vito Corleone',    'Principal', 1),
(2, 1, 2, 'Michael Corleone', 'Principal', 2),
(3, 2, 3, 'Woody',            'Principal', 1),
(4, 3, 4, 'Kim Ki-taek',      'Principal', 1);

INSERT INTO award (Id, AwardName, Category, Year, MovieId, ActorId, Result) VALUES
(1, 'Óscar',        'Mejor Película',          1973, 1, NULL, 'Ganador'),
(2, 'Óscar',        'Mejor Actor',             1973, 1, 1,    'Ganador'),
(3, 'Óscar',        'Mejor Actor de Reparto',  1973, 1, 2,    'Nominado'),
(4, 'Globo de Oro', 'Mejor Actor - Drama',     1973, 1, 1,    'Ganador'),
(5, 'Óscar',        'Mejor Guion Original',    1996, 2, NULL, 'Nominado'),
(6, 'Palma de Oro', 'Mejor Película',          2019, 3, NULL, 'Ganador'),
(7, 'Óscar',        'Mejor Película',          2020, 3, NULL, 'Ganador');

INSERT INTO soundtrack (Id, MovieId, SongTitle, Artist, Composer, Duration, AppearanceMinute, TrackType) VALUES
(1, 1, 'The Godfather Waltz',        'Nino Rota',      'Nino Rota',       '3:38', 1,   'Original'),
(2, 1, 'Luna Mezz''o Mare',          'Carlo Savina',   'Paolo Citorello', '2:45', 15,  'Licenciada'),
(3, 1, 'Speak Softly Love',          'Nino Rota',      'Nino Rota',       '3:10', 75,  'Original'),
(4, 2, 'You''ve Got a Friend in Me', 'Randy Newman',   'Randy Newman',    '2:04', 1,   'Original'),
(5, 2, 'Strange Things',             'Randy Newman',   'Randy Newman',    '4:00', 20,  'Original'),
(6, 2, 'I Will Go Sailing No More',  'Randy Newman',   'Randy Newman',    '2:58', 52,  'Original'),
(7, 3, 'Belt of Faith',              'Jung Jae-il',    'Jung Jae-il',     '3:41', 40,  'Original'),
(8, 3, 'In Ginocchio da Te',         'Gianni Morandi', 'Bruno Zambrini',  '2:43', 106, 'Licenciada');

-- Mismos hashes de la tabla user: Ana = Moderador.2026 | Carlos = Usuario.2026
INSERT INTO security (Id, Login, Password, Name, Role) VALUES
(1, 'ana.moderadora@peliculas.com', '10000.8vj/giGfKYYa7k/yLyTcfw==.J0BOf6t71iQuSB+u3YYN6UfS8amyAVnTKAJWq5pklFU=', 'Ana Rojas',      'Administrator'),
(2, 'carlos@mail.com',              '10000.CB3clV+2Oda76lR8ejA72A==.aPFOsz8jy8+ybItayFnv60sb//9gk9WFkaf3FH735qE=', 'Carlos Mendoza', 'Consumer');

INSERT INTO filming_location (Id, MovieId, PlaceName, City, Country, LocationType, ShootingStartDate, ShootingEndDate, SceneDescription) VALUES
(1, 1, 'Filmways Studios',          'Nueva York',          'Estados Unidos', 'Estudio',  '1971-03-29', '1971-06-30', 'Interiores de la casa Corleone y la oficina de Don Vito'),
(2, 1, 'Mansión de Longfellow Avenue','Nueva York',        'Estados Unidos', 'Exterior', '1971-04-01', '1971-04-30', 'Boda de Connie en el jardín de los Corleone'),
(3, 1, 'Bar Vitelli',               'Savoca',              'Italia',         'Exterior', '1971-07-05', '1971-07-15', 'Michael conoce a Apollonia y pide su mano'),
(4, 1, 'Castello degli Schiavi',    'Fiumefreddo di Sicilia','Italia',       'Exterior', '1971-07-16', '1971-07-30', 'Exilio de Michael en Sicilia'),
(5, 2, 'Pixar Animation Studios',   'Point Richmond',      'Estados Unidos', 'Estudio',  '1993-01-04', '1995-08-31', 'Producción completa de la animación'),
(6, 3, 'Goyang Aqua Studio',        'Goyang',              'Corea del Sur',  'Estudio',  '2018-05-18', '2018-09-19', 'Set de la casa de la familia Park'),
(7, 3, 'Ahyeon-dong',               'Seúl',                'Corea del Sur',  'Exterior', '2018-06-01', '2018-06-20', 'Barrio y semisótano de la familia Kim'),
(8, 4, 'Estudios Churubusco',       'Ciudad de México',    'México',         'Estudio',  '2026-03-02', '2026-08-28', 'Escenas de interiores de la película');

-- ---------------------------------------------------------------------
-- Usuario de conexión para la API (el mismo en la PC de todo el grupo)
-- ---------------------------------------------------------------------
CREATE USER IF NOT EXISTS 'peliculas'@'localhost' IDENTIFIED BY 'Peliculas.2026';
GRANT ALL PRIVILEGES ON DbPeliculas.* TO 'peliculas'@'localhost';
FLUSH PRIVILEGES;
