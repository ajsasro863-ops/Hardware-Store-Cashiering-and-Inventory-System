// ================= LOGIN =================
function login() {

    let user = document.getElementById("username").value;
    let pass = document.getElementById("password").value;

    if (user === "admin" && pass === "admin1234") {

        localStorage.setItem("role", "admin");
        window.location.href = "index.html";
    }
    else if (user === "cashier" && pass === "cashier1234") {

        localStorage.setItem("role", "cashier");
        window.location.href = "index.html";
    }
    else {
        alert("Invalid Login");
    }
}

// ================= SHOW SECTION =================
function showSection(id) {

    let sections = document.querySelectorAll("section");

    sections.forEach(section => {
        section.style.display = "none";
    });

    let target = document.getElementById(id);
    if (target) target.style.display = "block";
}

// ================= CHECKOUT =================
async function checkout() {

    if (cart.length === 0) {
        alert("Cart is Empty");
        return;
    }

    let total = parseFloat(document.getElementById("grandTotal").innerText) || 0;
    let payment = document.getElementById("paymentMethod").value;

    let items = [];

    for (let i = 0; i < cart.length; i++) {

        let c = cart[i];

       let product = products.find(p => p.productName === c.name);

        if (!product) continue;

        items.push({
            productId: product.id,
            quantity: c.qty,
            price: c.price
        });
    }

    if (items.length === 0) {
        alert("No valid items to checkout");
        return;
    }

    try {

        const response = await fetch("https://localhost:7270/api/Sales", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(items)
        });

        const text = await response.text();
        console.log("STATUS:", response.status);
        console.log("RESPONSE:", text);

        if (!response.ok) {
            alert("API ERROR:\n" + text);
            return;
        }

        const data = JSON.parse(text);

        alert("Checkout Successful! Sale ID: " + data.saleId);

        sales.push({
            invoice: "INV-" + data.saleId,
            total: total,
            payment: payment,
            cashier: localStorage.getItem("role"),
            date: new Date().toLocaleDateString()
        });

        localStorage.setItem("sales", JSON.stringify(sales));

        clearCart();
        loadDashboard();
        generateReport();

    } catch (err) {
        console.log("ERROR:", err);
        alert("Failed to connect to API");
    }
}

// ================= PRINT RECEIPT =================
function printReceipt() {

    if (cart.length === 0) {
        alert("Cart is Empty");
        return;
    }

    let receipt = `
        <h2>Hardware Store Receipt</h2>
        <hr>
    `;

    cart.forEach(item => {
        receipt += `
            <p>${item.name} x${item.qty} - ₱${item.price * item.qty}</p>
        `;
    });

    receipt += `
        <hr>
        <h3>Grand Total: ₱${document.getElementById("grandTotal").innerText}</h3>
    `;

    let win = window.open("", "", "width=400,height=600");
    win.document.write(receipt);
    win.document.close();
    win.print();
}

// ================= ROLE =================
function checkRole() {

    let role = localStorage.getItem("role");

    if (!role) {
        window.location.href = "login.html";
        return;
    }

    let users = document.getElementById("usersMenu");
    let reports = document.getElementById("reportsMenu");
    let cashier = document.getElementById("cashierMenu");

    // 🔥 AUTO SYNC START HERE
    if (role === "cashier") {

        loadProductsFromAPI();
        loadCategoryCombo();

        // 🔄 auto refresh every 5 seconds
        setInterval(() => {
            loadProductsFromAPI();
        }, 5000);

        if (users) users.style.display = "none";
        if (reports) reports.style.display = "none";
        if (cashier) cashier.style.display = "block";

        showSection("cashier");
    }

    else if (role === "admin") {

        loadCategoryCombo();
        loadProductsFromAPI();

        setInterval(() => {
            loadProductsFromAPI();
        }, 5000);

        if (users) users.style.display = "block";
        if (reports) reports.style.display = "block";
        if (cashier) cashier.style.display = "block";

        showSection("dashboard");
    }
}

// ================= LOGOUT =================
function logout() {

    localStorage.clear();
    window.location.href = "login.html";
}

// ================= STORAGE =================
let categories = JSON.parse(localStorage.getItem("categories")) || [];
let products = JSON.parse(localStorage.getItem("products")) || [];
let users = JSON.parse(localStorage.getItem("users")) || [];
let cart = JSON.parse(localStorage.getItem("cart")) || [];
let sales = JSON.parse(localStorage.getItem("sales")) || [];

// ================= CATEGORY =================
// ================= CATEGORY (API CONNECTED) =================
async function addCategory() {

    let name = document.getElementById("categoryName").value;
    let desc = document.getElementById("categoryDesc").value;

    if (!name || !desc) {
        alert("Please complete all fields");
        return;
    }

    let data = {
        id: 0,
        categoryName: name,
        description: desc,
        dateCreated: new Date().toISOString()
    };

    console.log("SENDING CATEGORY:", data);

    try {

        const response = await fetch("https://localhost:7270/api/Category", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        const text = await response.text();
        console.log("STATUS:", response.status);
        console.log("RESPONSE:", text);

        if (!response.ok) {
            alert("API ERROR:\n" + text);
            return;
        }

        alert("Category Added Successfully!");

        // refresh categories from API
        await loadCategoriesFromAPI();
await loadCategoryCombo();
loadProducts(); // optional refresh inventory

        clearCategory();

    } catch (error) {
        console.log("FETCH ERROR:", error);
        alert("Error: " + error.message);
    }
}

async function loadCategoryCombo() {

    try {
        const res = await fetch("https://localhost:7270/api/Category");
        const data = await res.json();

        categories = data;

        let combo = document.getElementById("productCategory");
        if (!combo) return;

        combo.innerHTML = `<option value="">Select Category</option>`;

        categories.forEach(c => {
            combo.innerHTML += `
                <option value="${c.id}">
                    ${c.categoryName}
                </option>
            `;
        });

    } catch (err) {
        console.log("Combo Load Error:", err);
    }
}

// ================= LOAD CATEGORY FROM API =================
async function loadCategoriesFromAPI() {

    try {

        const res = await fetch("https://localhost:7270/api/Category");
        const data = await res.json();

        categories = data;

        localStorage.setItem("categories", JSON.stringify(categories));

       

        loadCategoryCombo();

    } catch (err) {
        console.log("LOAD ERROR:", err);
    }
}

// ================= PRODUCTS =================
// ================= ADD PRODUCT =================
async function addProduct() {

    let name = document.getElementById("productName").value;
    let categoryId = Number(document.getElementById("productCategory").value);
    let price = Number(document.getElementById("productPrice").value);
    let stock = Number(document.getElementById("productStock").value);

    if (!name || !categoryId || !price || !stock) {
        alert("Please complete all fields");
        return;
    }

    let data = {
        productName: name,
        categoryId: categoryId,
        price: price,
        stock: stock,
        dateAdded: new Date().toISOString()
    };

    console.log("SENDING:", data);

    try {

        const response = await fetch("https://localhost:7270/api/products", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        const text = await response.text();

        console.log("STATUS:", response.status);
        console.log("RESPONSE:", text);

        if (!response.ok) {
            alert("API ERROR:\n" + text);
            return;
        }

        alert("Product Added Successfully!");

        // 🔥 reload products galing API
        await loadProductsFromAPI();

        // 🔥 save rin sa localStorage
        localStorage.setItem("products", JSON.stringify(products));

       

        // 🔥 refresh cashier
        renderProductsToCashier();

        // 🔥 refresh dashboard
        loadDashboard();

        // clear textbox
        document.getElementById("productName").value = "";
        document.getElementById("productPrice").value = "";
        document.getElementById("productStock").value = "";
        document.getElementById("productCategory").selectedIndex = 0;

    } catch (error) {

        console.log("FETCH ERROR:", error);
        alert("Error: " + error.message);
    }
}


// ================= LOAD PRODUCTS FROM API =================
async function loadProductsFromAPI() {

    try {

        const res = await fetch("https://localhost:7270/api/products");
        const data = await res.json();

        console.log(data);

        products = data;

        localStorage.setItem("products", JSON.stringify(products));

        // 🔥 cashier refresh
        renderProductsToCashier();

        // 🔥 dashboard refresh
        loadDashboard();

    } catch (err) {

        console.log("Products Load Error:", err);
    }
}


// ================= CASHIER PRODUCT LIST =================
function renderProductsToCashier() {

    let table = document.getElementById("cashierProducts");
    if (!table) return;

    table.innerHTML = "";

    products.forEach((p, i) => {

        table.innerHTML += `
            <tr>
                <td>${p.id}</td>
                <td>${p.productName}</td>
                <td>${p.categoryId}</td>
                <td>₱${p.price}</td>
                <td>${p.stock}</td>
                <td>
                    <button class="btn add" onclick="addToCart(${p.id})">
                        ADD
                    </button>
                </td>
            </tr>
        `;
    });
}

// ================= REPORTS =================
function loadReports() {
    generateReport();
}

function generateReport() {

    let type = document.getElementById("reportType").value;
    let table = document.getElementById("reportTable");

    if (!table) return;

    table.innerHTML = "";

    if (type === "Category Report") {

        categories.forEach((c, i) => {
            table.innerHTML += `
            <tr>
                <td>${i + 1}</td>
                <td>${c.date}</td>
                <td>CAT-${c.id}</td>
                <td>${c.name}</td>
                <td>---</td>
                <td>---</td>
                <td>Admin</td>
            </tr>
            `;
        });
    }

    else if (type === "Inventory Report") {

        let total = 0;

        products.forEach((p, i) => {

            let val = p.price * p.stock;
            total += val;

            table.innerHTML += `
            <tr>
                <td>${i + 1}</td>
                <td>${p.date}</td>
                <td>INV-${p.id}</td>
                <td>${p.name}</td>
                <td>₱${val.toFixed(2)}</td>
                <td>Inventory</td>
                <td>Admin</td>
            </tr>
            `;
        });
    }

    else if (type === "Cashier Report") {

        let totalSales = 0;

        sales.forEach((s, i) => {

            totalSales += parseFloat(s.total);

            table.innerHTML += `
            <tr>
                <td>${i + 1}</td>
                <td>${s.date}</td>
                <td>${s.invoice}</td>
                <td>Walk-in</td>
                <td>₱${s.total}</td>
                <td>${s.payment}</td>
                <td>${s.cashier}</td>
            </tr>
            `;
        });
    }
}

// ================= DASHBOARD =================
function loadDashboard() {

    document.getElementById("totalProducts").innerText = products.length;

    let stock = 0;

    products.forEach(p => {
        stock += parseInt(p.stock);
    });

    document.getElementById("totalStock").innerText = stock;

    document.getElementById("totalUsers").innerText = users.length;
}

// duplicate safe
function showSection(id) {

    let sections = document.querySelectorAll("section");

    sections.forEach(sec => {
        sec.style.display = "none";
    });

    let target = document.getElementById(id);
    if (target) target.style.display = "block";
}


function renderCart() {

    let table = document.getElementById("cartTableBody");

    if (!table) return;

    table.innerHTML = "";

    let total = 0;

    cart.forEach((c, i) => {

        let subtotal = c.price * c.qty;
        total += subtotal;

        table.innerHTML += `
            <tr>
                <td>${c.name}</td>
                <td>₱${c.price}</td>
                <td>${c.qty}</td>
                <td>₱${subtotal}</td>
                <td>
                    <button onclick="removeItem(${c.id})">
                        X
                    </button>
                </td>
            </tr>
        `;
    });

    document.getElementById("subtotal").innerText = total.toFixed(2);
    document.getElementById("grandTotal").innerText = total.toFixed(2);
}

function addToCart(id) {

    let product = products.find(p => p.id === id);

    if (!product) {
        alert("Product not found");
        return;
    }

    let existing = cart.find(c => c.id === id);

    if (existing) {
        existing.qty += 1;
    } else {
        cart.push({
            id: product.id,
            name: product.productName,
            price: product.price,
            qty: 1
        });
    }

    localStorage.setItem("cart", JSON.stringify(cart));

    renderCart(); // 🔥 update UI
}

// ================= REMOVE ITEM =================
function removeItem(id) {

    cart = cart.filter(item => item.id !== id);

    localStorage.setItem("cart", JSON.stringify(cart));

    renderCart();
}

// ================= CLEAR CART =================
function clearCart() {

    cart = [];

    localStorage.setItem("cart", JSON.stringify(cart));

    renderCart();
}

// ================= HOLD SALE =================
function holdSale() {

    if (cart.length === 0) {
        alert("Cart is Empty");
        return;
    }

    localStorage.setItem("holdCart", JSON.stringify(cart));

    clearCart();

    alert("Sale Held Successfully");
}

// ================= RESUME SALE =================
function resumeSale() {

    let holdCart = JSON.parse(localStorage.getItem("holdCart")) || [];

    if (holdCart.length === 0) {
        alert("No Held Sale");
        return;
    }

    cart = holdCart;

    localStorage.setItem("cart", JSON.stringify(cart));

    renderCart();

    alert("Sale Resumed");
}

