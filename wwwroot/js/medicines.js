let allMedicines = [];

window.onload = function () {

    loadMedicines();

    document
        .getElementById('medicineForm')
        .addEventListener('submit', addMedicine);

    document
        .getElementById('searchBox')
        .addEventListener('input', searchMedicines);
};

async function loadMedicines() {

    const response =
        await fetch('/api/medicines');

    allMedicines =
        await response.json();

    const tbody =
        document.querySelector('#medicineTable tbody');

    tbody.innerHTML = '';

    renderMedicines(allMedicines);
}

function renderMedicines(medicines) {

    const tbody =
        document.querySelector('#medicineTable tbody');

    tbody.innerHTML = '';

    medicines.forEach(medicine => {

        const row =
            document.createElement('tr');

        const expiryDate =
            new Date(medicine.expiryDate);

        const today =
            new Date();

        const daysRemaining =
            (expiryDate - today) /
            (1000 * 60 * 60 * 24);

        if (daysRemaining < 30) {
            row.classList.add('expiry-warning');
        }
        else if (medicine.quantity < 10) {
            row.classList.add('stock-warning');
        }

        row.innerHTML = `
            <td>${medicine.fullName}</td>
            <td>${formatDate(medicine.expiryDate)}</td>
            <td>${medicine.quantity}</td>
            <td>${medicine.price}</td>
            <td>${medicine.brand}</td>
            <td>
                <button
                    class="btn btn-sm btn-success"
                    onclick="sellMedicine('${medicine.id}')">
                    Sell
                </button>
            </td>
        `;

        tbody.appendChild(row);
    });
}

function searchMedicines() {

    const searchText =
        document
            .getElementById('searchBox')
            .value
            .toLowerCase();

    const filteredMedicines =
        allMedicines.filter(medicine =>
            medicine.fullName
                .toLowerCase()
                .includes(searchText));

    renderMedicines(filteredMedicines);
}
async function addMedicine(event) {

    event.preventDefault();

    const medicine = {
        fullName: document.getElementById('fullName').value,
        notes: document.getElementById('notes').value,
        expiryDate: document.getElementById('expiryDate').value,
        quantity: parseInt(document.getElementById('quantity').value),
        price: parseFloat(document.getElementById('price').value),
        brand: document.getElementById('brand').value
    };

    const response = await fetch('/api/medicines', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(medicine)
    });

    if (!response.ok) {
        alert('Failed to add medicine');
        return;
    }

    document.getElementById('medicineForm').reset();

    await loadMedicines();
}

function formatDate(dateValue) {

    return new Date(dateValue)
        .toLocaleDateString();
}


async function sellMedicine(medicineId) {

    const quantity =
        prompt("Enter quantity to sell:");

    if (!quantity) {
        return;
    }

    const response = await fetch(
        '/api/sales',
        {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                medicineId: medicineId,
                quantitySold: parseInt(quantity)
            })
        });

    if (!response.ok) {

        const error =
            await response.text();

        alert(error);

        return;
    }

    await loadMedicines();

    alert("Sale completed.");
}