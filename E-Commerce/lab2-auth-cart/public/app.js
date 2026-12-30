
let email = "";

async function send(url, data = {}) {
    let res = await fetch(url, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });

    return await res.text();
}

// Signup
if (document.querySelector("#signup")) {
    document.querySelector("#signup").addEventListener("submit", async e => {
        e.preventDefault();

        let data = Object.fromEntries(new FormData(e.target));
        let msg = await send("/signup", data);

        document.querySelector("#status").textContent = msg;

        if (msg === "Signup successful!") {
            setTimeout(() => {
                window.location.href = "login.html";
            }, 1000);
        }
    });
}

// Login
if (document.querySelector("#login")) {
    document.querySelector("#login").addEventListener("submit", async e => {
        e.preventDefault();

        let data = Object.fromEntries(new FormData(e.target));

        try {
            let msg = await send("/login", data);

            document.querySelector("#status").textContent = msg;

            if (msg.trim() === "Login successful!") {
                localStorage.setItem("email", data.email);

                setTimeout(() => {
                    window.location.href = "products.html";
                }, 500);
            }
        } catch (error) {
            document.querySelector("#status").textContent = "Login error!";
            console.log(error);
        }
    });
}

// Products
if (document.querySelector(".products")) {
    email = localStorage.getItem("email");

    if (!email) {
        window.location.href = "login.html";
    } else {
        document.querySelector("#welcome").textContent =
            "Welcome, " + email;
    }

    document.querySelectorAll(".order").forEach(btn => {
        btn.addEventListener("click", async () => {
            let product = btn.dataset.product;
            let price = btn.dataset.price;

            let msg = await send("/order", {
                email: email,
                product: product,
                price: price
            });

            document.querySelector("#status").textContent = msg;
        });
    });
}
