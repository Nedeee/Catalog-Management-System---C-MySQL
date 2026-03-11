CREATE DATABASE IF NOT EXISTS catalog;
USE catalog;

CREATE TABLE studenti (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nume VARCHAR(100),
    prenume VARCHAR(100),
    email VARCHAR(100),
    grupa VARCHAR(50)
);

CREATE TABLE discipline (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nume VARCHAR(100),
    acronim VARCHAR(20),
    tip_evaluare VARCHAR(20)
);

CREATE TABLE note (
    id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT,
    disciplina_id INT,
    nota INT,
    data_notarii DATETIME,
    FOREIGN KEY (student_id) REFERENCES studenti(id),
    FOREIGN KEY (disciplina_id) REFERENCES discipline(id)
);

CREATE USER 'user_catalog1'@'localhost' IDENTIFIED BY 'SperSaMearga';
GRANT SELECT, INSERT, UPDATE, DELETE ON catalog.* TO 'user_catalog1'@'localhost';
FLUSH PRIVILEGES;

