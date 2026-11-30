CREATE DATABASE WallPainting;
USE WallPainting;
CREATE TABLE users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    pfp_url VARCHAR(500)
);

USE WallPainting;
CREATE TABLE Achievements (
    id INT AUTO_INCREMENT PRIMARY KEY,
    time TIME NOT NULL,
    steps INT NOT NULL,
    player_id INT NOT NULL,
    level INT NOT NULL,
    FOREIGN KEY (player_id) REFERENCES users(id)
);
