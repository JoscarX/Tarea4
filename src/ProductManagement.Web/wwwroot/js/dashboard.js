const canvas = document.getElementById("inventory-chart");

new Chart(canvas, {
    type: "bar",
    data: {
        labels: ["Entradas", "Salidas"],
        datasets: [{
            label: "Unidades",
            data: [Number(canvas.dataset.entries), Number(canvas.dataset.exits)],
            backgroundColor: ["#18794e", "#365486"],
            maxBarThickness: 80
        }]
    },
    options: {
        responsive: true,
        maintainAspectRatio: false,
        animation: false,
        plugins: { legend: { display: false } },
        scales: { y: { beginAtZero: true, ticks: { precision: 0 } } }
    }
});
