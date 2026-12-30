
const express = require("express");
const mysql = require("mysql2");
const app = express();

app.use(express.json());
app.use(express.static("public"));

const db = mysql.createConnection({
    host: "localhost",
    user: "root",
    password: "",
    database: "ecommerce"
});

db.connect(err => {
    if (err) throw err;
    console.log("Database Connected");
});

// Signup
app.post("/signup", (req, res) => {
    const { name, email, password } = req.body;

    db.query(
        "INSERT INTO members(name,email,password) VALUES(?,?,?)",
        [name, email, password],
        err => {
            if (err) {
                console.log(err);
                return res.send("Signup failed");
            }

            res.send("Signup successful!");
        }
    );
});

// Login
app.post("/login", (req, res) => {
    const { email, password } = req.body;

    db.query(
        "SELECT * FROM members WHERE email=? AND password=?",
        [email, password],
        (err, rows) => {
            if (err) {
                console.log(err);
                return res.send("Login failed");
            }

            if (rows.length > 0) {
                res.send("Login successful!");
            } else {
                res.send("Invalid email or password");
            }
        }
    );
});

// Order
app.post("/order", (req, res) => {
    const { email, product, price } = req.body;

    db.query(
        "INSERT INTO purchases(email,product,price) VALUES(?,?,?)",
        [email, product, price],
        err => {
            if (err) {
                console.log(err);
                return res.send("Order failed");
            }

            res.send("Order placed successfully!");
        }
    );
});

// Start server
app.listen(3002, () => {
    console.log("Server running on port 3002");
});
