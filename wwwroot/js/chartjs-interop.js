// Chart.js Interop for Blazor
window.chartJsInterop = {
    charts: {},

    createChart: function (canvasId, chartType, dataJson, optionsJson) {
        try {
            console.log(`Creating chart: ${canvasId}, type: ${chartType}`);
            
            const canvas = document.getElementById(canvasId);
            if (!canvas) {
                console.error(`Canvas with id '${canvasId}' not found`);
                return false;
            }

            const ctx = canvas.getContext('2d');
            
            // Parse JSON strings
            let data, options;
            try {
                data = typeof dataJson === 'string' ? JSON.parse(dataJson) : dataJson;
                options = typeof optionsJson === 'string' ? JSON.parse(optionsJson) : (optionsJson || {});
            } catch (parseError) {
                console.error('Error parsing JSON:', parseError);
                console.log('DataJson:', dataJson);
                console.log('OptionsJson:', optionsJson);
                return false;
            }

            console.log('Chart data:', data);
            console.log('Chart options:', options);
            
            // Destroy existing chart if it exists
            if (this.charts[canvasId]) {
                console.log(`Destroying existing chart: ${canvasId}`);
                this.charts[canvasId].destroy();
            }

            // Ensure options has proper defaults for responsive behavior
            options = {
                responsive: true,
                maintainAspectRatio: false,
                ...options
            };

            // Add gradient fills for line charts
            if (chartType === 'line' && data.datasets) {
                data.datasets.forEach(dataset => {
                    if (dataset.fill && dataset.borderColor) {
                        try {
                            const gradient = ctx.createLinearGradient(0, 0, 0, 400);
                            const color = dataset.borderColor;
                            
                            // Create gradient from border color
                            if (color.startsWith('rgb')) {
                                const rgbaStart = color.replace(')', ', 0.2)').replace('rgb', 'rgba');
                                const rgbaEnd = color.replace(')', ', 0.01)').replace('rgb', 'rgba');
                                gradient.addColorStop(0, rgbaStart);
                                gradient.addColorStop(1, rgbaEnd);
                                dataset.backgroundColor = gradient;
                            } else {
                                // Fallback for hex colors
                                dataset.backgroundColor = color + '20';
                            }
                        } catch (gradientError) {
                            console.warn('Error creating gradient:', gradientError);
                        }
                    }
                });
            }

            // Create new chart
            console.log(`Instantiating Chart.js for ${canvasId}`);
            this.charts[canvasId] = new Chart(ctx, {
                type: chartType,
                data: data,
                options: options
            });

            console.log(`Chart created successfully: ${canvasId}`);
            return true;
        } catch (error) {
            console.error(`Error creating chart ${canvasId}:`, error);
            console.error('Stack trace:', error.stack);
            return false;
        }
    },

    updateChart: function (canvasId, dataJson, optionsJson) {
        try {
            if (!this.charts[canvasId]) {
                console.warn(`Chart with id '${canvasId}' not found, attempting to create it`);
                return this.createChart(canvasId, 'line', dataJson, optionsJson);
            }

            console.log(`Updating chart: ${canvasId}`);

            if (dataJson) {
                const data = typeof dataJson === 'string' ? JSON.parse(dataJson) : dataJson;
                this.charts[canvasId].data = data;
            }

            if (optionsJson) {
                const options = typeof optionsJson === 'string' ? JSON.parse(optionsJson) : optionsJson;
                this.charts[canvasId].options = options;
            }

            this.charts[canvasId].update('none'); // Update without animation for smoother transitions
            console.log(`Chart updated successfully: ${canvasId}`);
            return true;
        } catch (error) {
            console.error(`Error updating chart ${canvasId}:`, error);
            return false;
        }
    },

    destroyChart: function (canvasId) {
        try {
            if (this.charts[canvasId]) {
                console.log(`Destroying chart: ${canvasId}`);
                this.charts[canvasId].destroy();
                delete this.charts[canvasId];
                return true;
            }
            return false;
        } catch (error) {
            console.error(`Error destroying chart ${canvasId}:`, error);
            return false;
        }
    },

    resizeChart: function (canvasId) {
        try {
            if (this.charts[canvasId]) {
                this.charts[canvasId].resize();
                return true;
            }
            return false;
        } catch (error) {
            console.error(`Error resizing chart ${canvasId}:`, error);
            return false;
        }
    }
};

