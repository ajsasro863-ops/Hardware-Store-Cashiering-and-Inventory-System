// 🔥 PALITAN MO PORT NG API MO
const apiUrl = "https://localhost:7270/api";

// LOAD PRODUCTS
async function loadProducts() {
    const res = await fetch(apiUrl);
    const data = await res.json();

    let rows = "";

    data.forEach(p => {
        rows += `
            <tr>
                <td>${p.productId}</td>
                <td>${p.productName}</td>
                <td>${p.price}</td>
                <td>${p.stock}</td>
            </tr>
        `;
    });

    document.getElementById("productTable").innerHTML = rows;
    document.getElementById("totalProducts").innerText = data.length;
}

// ADD PRODUCT
document.getElementById("productForm").addEventListener("submit", async function(e) {
    e.preventDefault();

    const product = {
        productName: document.getElementById("name").value,
        price: parseFloat(document.getElementById("price").value),
        stock: parseInt(document.getElementById("stock").value)
    };

    await fetch(apiUrl, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(product)
    });

    alert("Product Added!");
    loadProducts();
    this.reset();
});

// INITIAL LOAD
loadProducts();