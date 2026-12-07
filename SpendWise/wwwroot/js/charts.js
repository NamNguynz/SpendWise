window.spendwiseCharts = {
    charts: {},
    _destroy: function (id) {
        if (this.charts[id]) {
            this.charts[id].destroy();
            delete this.charts[id];
        }
    },
    renderTrend: function (id, labels, incomeData, expenseData) {
        const el = document.getElementById(id);
        if (!el || typeof Chart === 'undefined') return;
        this._destroy(id);
        this.charts[id] = new Chart(el, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    { label: 'Thu nhập', data: incomeData, backgroundColor: 'rgba(94, 234, 212, 0.75)', borderColor: '#5eead4', borderWidth: 1, borderRadius: 6 },
                    { label: 'Chi tiêu', data: expenseData, backgroundColor: 'rgba(45, 55, 72, 0.18)', borderColor: '#718096', borderWidth: 1, borderRadius: 6 }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { position: 'bottom' } },
                scales: { y: { beginAtZero: true, ticks: { callback: function (v) { return new Intl.NumberFormat('vi-VN').format(v); } } } }
            }
        });
    },
    renderCategoryRatio: function (id, labels, values) {
        const el = document.getElementById(id);
        if (!el || typeof Chart === 'undefined') return;
        this._destroy(id);
        const colors = ['#5eead4', '#2D3748', '#A0AEC0', '#4FD1C5', '#718096', '#CBD5E0', '#81E6D9', '#1A202C', '#E2E8F0', '#38B2AC'];
        this.charts[id] = new Chart(el, {
            type: 'doughnut',
            data: {
                labels: labels,
                datasets: [{ data: values, backgroundColor: labels.map((_, i) => colors[i % colors.length]), borderWidth: 0 }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { position: 'bottom' } }
            }
        });
    }
};