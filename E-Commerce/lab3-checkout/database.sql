CREATE DATABASE IF NOT EXISTS ecommerce_lab3;
USE ecommerce_lab3;

CREATE TABLE IF NOT EXISTS checkout_orders (
  checkout_id INT AUTO_INCREMENT PRIMARY KEY,
  billing_address VARCHAR(255) NOT NULL,
  email VARCHAR(150) NOT NULL,
  esewa_id VARCHAR(10) NOT NULL,
  signature_name VARCHAR(100) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
