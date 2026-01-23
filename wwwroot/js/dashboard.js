window.renderChart = (id, canvas, type, labels, data, colors) => {
    if (window.charts && window.charts[id]) {
        window.charts[id].destroy();
    }
    if (!window.charts) window.charts = {};

    const ctx = canvas.getContext('2d');
    window.charts[id] = new Chart(ctx, {
        type: type,
        data: {
            labels: labels,
            datasets: [{
                data: data,
                backgroundColor: colors,
                borderWidth: 0
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            animation: {
                duration: 500
            },
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: {
                        boxWidth: 12,
                        padding: 15,
                        font: { size: 10 }
                    }
                }
            }
        }
    });

    // Handle resizing of the container
    const resizeObserver = new ResizeObserver(() => {
        if (window.charts[id]) {
            window.charts[id].resize();
        }
    });
    resizeObserver.observe(canvas.parentElement);
};

window.initSortable = (element, dotNetHelper) => {
    new Sortable(element, {
        animation: 150,
        ghostClass: 'sortable-ghost',
        handle: '.card-header', // Use header as drag handle
        onEnd: (evt) => {
            dotNetHelper.invokeMethodAsync('OnReorder', evt.oldIndex, evt.newIndex);
        }
    });
};
