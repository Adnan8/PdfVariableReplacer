window.renderChart = (id, canvas, type, labels, data, colors) => {
    // Thorough cleanup of old chart instances
    if (window.charts && window.charts[id]) {
        window.charts[id].destroy();
        delete window.charts[id];
    }
    if (!window.charts) window.charts = {};

    const ctx = canvas.getContext('2d');

    // Check if labels and data are valid
    if (!labels || !data || data.length === 0) {
        console.warn('No data provided to renderChart for id:', id);
        return;
    }

    window.charts[id] = new Chart(ctx, {
        type: type,
        data: {
            labels: labels,
            datasets: [{
                data: data,
                backgroundColor: colors,
                borderWidth: 1,
                borderColor: 'rgba(255,255,255,0.2)'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            animation: {
                duration: 400
            },
            plugins: {
                legend: {
                    display: data.length > 0,
                    position: 'bottom',
                    labels: {
                        boxWidth: 10,
                        padding: 10,
                        font: { size: 10, family: 'Inter, system-ui' },
                        usePointStyle: true
                    }
                },
                tooltip: {
                    backgroundColor: 'rgba(0,0,0,0.8)',
                    padding: 10,
                    titleFont: { size: 12 },
                    bodyFont: { size: 12 }
                }
            }
        }
    });

    // Ensure we only have one ResizeObserver per canvas
    if (!window.chartObservers) window.chartObservers = {};
    if (!window.chartObservers[id]) {
        window.chartObservers[id] = new ResizeObserver(() => {
            if (window.charts[id]) {
                window.charts[id].resize();
            }
        });
        window.chartObservers[id].observe(canvas.parentElement);
    }
};

window.initSortable = (element, dotNetHelper) => {
    if (element._sortable) {
        element._sortable.destroy();
    }
    element._sortable = new Sortable(element, {
        animation: 150,
        ghostClass: 'sortable-ghost',
        handle: '.widget-container-drag-handle',
        onEnd: (evt) => {
            dotNetHelper.invokeMethodAsync('OnReorder', evt.oldIndex, evt.newIndex);
        }
    });
};
