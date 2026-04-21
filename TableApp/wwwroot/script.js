async function loadConfig() {
    const response = await fetch('/config');
    const config = await response.json();

    const table = document.getElementById('myTable');
    if (!table) return; // Safety check

    table.innerHTML = "";

    for (let r = 0; r < config.rows; r++) {
        const row = document.createElement('tr');
        for (let c = 0; c < config.cols; c++) {
            const cell = document.createElement('td');
            cell.textContent = `Row ${r + 1} Col ${c + 1}`;
            row.appendChild(cell);
        }
        table.appendChild(row);
    }
}

// Wait for the DOM to be ready
document.addEventListener('DOMContentLoaded', loadConfig);
