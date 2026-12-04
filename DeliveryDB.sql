CREATE DATABASE DeliveryDB;
USE DeliveryDB;

CREATE TABLE Delivery (
    id INT AUTO_INCREMENT PRIMARY KEY,
    sender VARCHAR(50) NOT NULL,
    receiver VARCHAR(50) NOT NULL,
    address VARCHAR(200),
    delivery_type VARCHAR(30),
    status VARCHAR(20),
    send_date DATE
);