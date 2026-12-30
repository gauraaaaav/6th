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

app.post("/order", (req, res) => {
    const { name, email, password, phone, address, product, price } = req.body;

    let sql = "INSERT INTO users(name,email,password,phone,address) VALUES(?,?,?,?,?)";

    db.query(sql, [name, email, password, phone, address], (err, data) => {
        if (err) {
            console.log("User Error:", err);
            return res.send("User saving failed");
}

        let uid = data.insertId;

        db.query(
            "INSERT INTO orders(user_id,product,price) VALUES(?,?,?)",
            [uid, product, price],
            err => {
                if (err) {
                    console.log("Order Error:", err);
                    return res.send("Order failed");
                }
                res.send("Order placed successfully!");
            }
        );
    });
});


app.listen(3000, () => console.log("Server running on port 3000"));