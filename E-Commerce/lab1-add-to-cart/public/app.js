let p = "";
let price = 0;

function order(n, v) {
    p = n;
    price = v;
    document.getElementById("msg").innerHTML =
        "Selected: " + p + " - Rs. " + price;
}

document.getElementById("frm").onsubmit = function(e) {
    e.preventDefault();

    if (p == "") {
        alert("Select a product first");
        return;
    }

    let data = {
        name: document.getElementById("name").value,
        email: document.getElementById("email").value,
        password: document.getElementById("password").value,
        phone: document.getElementById("phone").value,
        address: document.getElementById("address").value,
        product: p,
        price: price
    };

    fetch("/order", {
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify(data)
    })
    .then(res => res.text())
    .then(msg => alert(msg));
};