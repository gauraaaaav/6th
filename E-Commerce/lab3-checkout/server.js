const express = require("express");
const mysql = require("mysql2");
const path = require("path");

const app = express();

app.use(express.json());
app.use(express.static(path.join(__dirname, "public")));

const db = mysql.createConnection({
    host: "localhost",
    user: "root",
    password: "",
    database: "ecommerce"
});

db.connect(err => {
    if (err) {
        console.log("Database connection error:", err.message);
        return;
    }
    console.log("Database connected!");
});

app.post("/api/checkout", (req, res) => {
    const { address, email, esewaId, signature } = req.body;

    if (!address || !email || !esewaId || !signature) {
        return res.status(400).json({ message: "Please fill all fields." });
    }

    const sql = `INSERT INTO checkout_orders
    (billing_address, email, esewa_id, signature_name)
    VALUES (?, ?, ?, ?)`;

    db.query(sql, [address, email, esewaId, signature], (err) => {
        if (err) {
            console.log("Save error:", err.message);
            return res.status(500).json({ message: err.message });
        }

        res.json({ message: "Checkout details saved successfully!" });
    });
});

app.listen(3004, () => {
    console.log("Lab 3 running at http://localhost:3004");
}); 