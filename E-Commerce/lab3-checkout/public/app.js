const steps = document.querySelectorAll(".step");
const tabs = document.querySelectorAll(".tabs span");

function showStep(n) {
    steps.forEach(step => {
        step.hidden = Number(step.dataset.step) !== n;
    });

    tabs.forEach((tab, i) => {
        tab.classList.toggle("active", i === n - 1);
    });
}

// Step 1: Address validation
document.querySelector("#toPayment").onclick = () => {
    let address = document.querySelector("#address").value.trim();
    let email = document.querySelector("#email").value.trim();

    if (address.length < 5 || !/^\S+@\S+\.\S+$/.test(email)) {
        document.querySelector("#addressError").textContent =
            "Enter a valid address and email.";
        return;
    }

    document.querySelector("#addressError").textContent = "";
    showStep(2);
};

// Step 2: Payment validation
document.querySelector("#toReview").onclick = () => {
    let id = document.querySelector("#esewaId").value.trim();

    if (!/^\d{10}$/.test(id)) {
        document.querySelector("#paymentError").textContent =
            "eSewa ID must contain 10 digits.";
        return;
    }

    document.querySelector("#paymentError").textContent = "";

    let address = document.querySelector("#address").value;
    let email = document.querySelector("#email").value;

    document.querySelector("#summary").innerHTML =
        `<p>Address: ${address}</p>
         <p>Email: ${email}</p>
         <p>eSewa ID: ${id}</p>`;

    showStep(3);
};

// Back buttons
document.querySelector("#backAddress").onclick = () => showStep(1);
document.querySelector("#backPayment").onclick = () => showStep(2);

// Submit checkout
document.querySelector("#checkoutForm").onsubmit = async (e) => {
    e.preventDefault();

    let address = document.querySelector("#address").value;
    let email = document.querySelector("#email").value;
    let esewaId = document.querySelector("#esewaId").value;
    let signature = document.querySelector("#signature").value.trim();

    if (!/^[A-Za-z ]{3,100}$/.test(signature)) {
        document.querySelector("#reviewError").textContent =
            "Enter a valid signature name.";
        return;
    }

    let details = { address, email, esewaId, signature };

    try {
        let response = await fetch("/api/checkout", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(details)
        });

        let data = await response.json();

        if (!response.ok) {
            throw new Error(data.message);
        }

        alert(data.message);
        e.target.reset();
        document.querySelector("#reviewError").textContent = "";
        showStep(1);

    } catch (err) {
        document.querySelector("#reviewError").textContent = err.message;
    }
};