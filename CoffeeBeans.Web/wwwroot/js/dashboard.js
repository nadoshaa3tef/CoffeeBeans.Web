$(function () {
    const ctx = document.getElementById('salesChart').getContext('2d');

    function formatLabels(data) {
        return data.map(d => {
            const date = new Date(d.date);
            return date.toLocaleDateString('ar-EG', { day: '2-digit', month: '2-digit' });
        });
    }

    let chart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: formatLabels(last7Days),
            datasets: [{
                label: 'المبيعات (ج.م)',
                data: last7Days.map(d => d.total),
                backgroundColor: '#8b5e3c',
                borderRadius: 6
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return context.parsed.y.toFixed(2) + ' ج.م';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });

    // التبديل بين 7 أيام و30 يوم
    $('.chart-tab').on('click', function () {
        $('.chart-tab').removeClass('active');
        $(this).addClass('active');

        const range = $(this).data('range');
        const data = range == 7 ? last7Days : last30Days;

        chart.data.labels = formatLabels(data);
        chart.data.datasets[0].data = data.map(d => d.total);
        chart.update();
    });
});