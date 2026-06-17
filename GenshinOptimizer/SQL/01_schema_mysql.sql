-- ============================================================
--  Genshin Impact DB  –  MySQL / MariaDB (XAMPP)
--  Spusť v phpMyAdmin nebo přes příkazovou řádku:
--    mysql -u root -p genshin < 01_schema_mysql.sql
-- ============================================================

CREATE DATABASE IF NOT EXISTS genshin
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE genshin;

-- ------------------------------------------------------------
-- 0. DROP tabulek (bezpečné pořadí kvůli FK)
-- ------------------------------------------------------------
SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS Vybaveni_Postavy;
DROP TABLE IF EXISTS Schopnost;
DROP TABLE IF EXISTS Artefakt;
DROP TABLE IF EXISTS Artefaktovy_Set;
DROP TABLE IF EXISTS Zbran;
DROP TABLE IF EXISTS Postava;
DROP TABLE IF EXISTS Region;
DROP TABLE IF EXISTS Typ_Schopnosti;
DROP TABLE IF EXISTS Typ_Slotu;
DROP TABLE IF EXISTS Typ_Zbrane;
DROP TABLE IF EXISTS Element;
SET FOREIGN_KEY_CHECKS = 1;

-- ============================================================
-- 1. ČÍSELNÍKY
-- ============================================================

CREATE TABLE Element (
    id    INT AUTO_INCREMENT PRIMARY KEY,
    nazev VARCHAR(20) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE Typ_Zbrane (
    id    INT AUTO_INCREMENT PRIMARY KEY,
    nazev VARCHAR(20) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE Typ_Slotu (
    id    INT AUTO_INCREMENT PRIMARY KEY,
    nazev VARCHAR(30) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE Typ_Schopnosti (
    id    INT AUTO_INCREMENT PRIMARY KEY,
    nazev VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- ============================================================
-- 2. HLAVNÍ TABULKY
-- ============================================================

CREATE TABLE Region (
    id     INT AUTO_INCREMENT PRIMARY KEY,
    nazev  VARCHAR(50)  NOT NULL UNIQUE,
    archon VARCHAR(100)
) ENGINE=InnoDB;

CREATE TABLE Postava (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    jmeno        VARCHAR(100) NOT NULL UNIQUE,
    element_id   INT NOT NULL,
    role         VARCHAR(50),
    zbran_typ_id INT NOT NULL,
    region_id    INT NOT NULL,
    CONSTRAINT fk_postava_element   FOREIGN KEY (element_id)   REFERENCES Element(id),
    CONSTRAINT fk_postava_zbran_typ FOREIGN KEY (zbran_typ_id) REFERENCES Typ_Zbrane(id),
    CONSTRAINT fk_postava_region    FOREIGN KEY (region_id)    REFERENCES Region(id)
) ENGINE=InnoDB;

CREATE TABLE Zbran (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    nazev      VARCHAR(100) NOT NULL UNIQUE,
    typ_id     INT NOT NULL,
    vzacnost   TINYINT CHECK (vzacnost BETWEEN 1 AND 5),
    lvl_zbrane SMALLINT DEFAULT 1 CHECK (lvl_zbrane BETWEEN 1 AND 90),
    CONSTRAINT fk_zbran_typ FOREIGN KEY (typ_id) REFERENCES Typ_Zbrane(id)
) ENGINE=InnoDB;

CREATE TABLE Artefaktovy_Set (
    id        INT AUTO_INCREMENT PRIMARY KEY,
    nazev     VARCHAR(100) NOT NULL UNIQUE,
    bonus_2ks TEXT,
    bonus_4ks TEXT
) ENGINE=InnoDB;

CREATE TABLE Artefakt (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    nazev          VARCHAR(100) NOT NULL,
    typ_slotu_id   INT NOT NULL,
    lvl_artefaktu  TINYINT DEFAULT 0 CHECK (lvl_artefaktu BETWEEN 0 AND 20),
    set_id         INT,
    CONSTRAINT fk_artefakt_slot FOREIGN KEY (typ_slotu_id) REFERENCES Typ_Slotu(id),
    CONSTRAINT fk_artefakt_set  FOREIGN KEY (set_id)       REFERENCES Artefaktovy_Set(id)
) ENGINE=InnoDB;

CREATE TABLE Schopnost (
    id                INT AUTO_INCREMENT PRIMARY KEY,
    postava_id        INT NOT NULL,
    nazev             VARCHAR(100) NOT NULL,
    typ_schopnosti_id INT NOT NULL,
    popis             TEXT,
    CONSTRAINT fk_schopnost_postava FOREIGN KEY (postava_id)        REFERENCES Postava(id) ON DELETE CASCADE,
    CONSTRAINT fk_schopnost_typ     FOREIGN KEY (typ_schopnosti_id) REFERENCES Typ_Schopnosti(id)
) ENGINE=InnoDB;

CREATE TABLE Vybaveni_Postavy (
    postava_id    INT PRIMARY KEY,
    zbran_id      INT,
    artefakt_1_id INT,
    artefakt_2_id INT,
    artefakt_3_id INT,
    artefakt_4_id INT,
    artefakt_5_id INT,
    CONSTRAINT fk_vyb_postava FOREIGN KEY (postava_id)    REFERENCES Postava(id),
    CONSTRAINT fk_vyb_zbran   FOREIGN KEY (zbran_id)      REFERENCES Zbran(id),
    CONSTRAINT fk_vyb_art1    FOREIGN KEY (artefakt_1_id) REFERENCES Artefakt(id),
    CONSTRAINT fk_vyb_art2    FOREIGN KEY (artefakt_2_id) REFERENCES Artefakt(id),
    CONSTRAINT fk_vyb_art3    FOREIGN KEY (artefakt_3_id) REFERENCES Artefakt(id),
    CONSTRAINT fk_vyb_art4    FOREIGN KEY (artefakt_4_id) REFERENCES Artefakt(id),
    CONSTRAINT fk_vyb_art5    FOREIGN KEY (artefakt_5_id) REFERENCES Artefakt(id)
) ENGINE=InnoDB;

-- ============================================================
-- 3. ČÍSELNÍKY – data
-- ============================================================

INSERT INTO Element (nazev) VALUES
    ('Anemo'),('Geo'),('Electro'),('Dendro'),('Hydro'),('Pyro'),('Cryo');

INSERT INTO Typ_Zbrane (nazev) VALUES
    ('Sword'),('Claymore'),('Polearm'),('Bow'),('Catalyst');

INSERT INTO Typ_Slotu (nazev) VALUES
    ('Flower of Life'),('Plume of Death'),('Sands of Eon'),
    ('Goblet of Eonothem'),('Circlet of Logos');

INSERT INTO Typ_Schopnosti (nazev) VALUES
    ('Normal Attack'),('Elemental Skill'),('Elemental Burst'),
    ('1st Ascension Passive'),('4th Ascension Passive'),('Utility Passive');

-- ============================================================
-- 4. REGIONY
-- ============================================================
INSERT INTO Region (nazev, archon) VALUES
    ('Mondstadt', 'Barbatos'),
    ('Liyue',     'Morax / Rex Lapis'),
    ('Inazuma',   'Baal / Raiden Shogun'),
    ('Sumeru',    'Lesser Lord Kusanali / Nahida'),
    ('Fontaine',  'Focalors / Furina'),
    ('Natlan',    'Pyro Archon'),
    ('Snezhnaya', 'Tsaritsa');
