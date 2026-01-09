function plot_raw_modulated(filename)
    % Read the CSV file
    data = dlmread(filename, ',', 1, 0); % Skip header

    time = data(:, 1);
    raw = data(:, 2);
    modulated = data(:, 3);

    % Create figure
    figure('Position', [100, 100, 1200, 600]);

    % Plot raw signal
    subplot(2,1,1);
    plot(time, raw, 'b-', 'LineWidth', 1.5);
    title('Raw Signal', 'FontSize', 14, 'FontWeight', 'bold');
    xlabel('Time (s)', 'FontSize', 12);
    ylabel('Amplitude', 'FontSize', 12);
    grid on;

    % Plot modulated signal
    subplot(2,1,2);
    plot(time, modulated, 'r-', 'LineWidth', 1.5);
    title('Modulated Signal', 'FontSize', 14, 'FontWeight', 'bold');
    xlabel('Time (s)', 'FontSize', 12);
    ylabel('Amplitude', 'FontSize', 12);
    grid on;

    % Save figure
    print('raw_modulated.png', '-dpng');
    disp('Figure saved as raw_modulated.png');
end

% Usage: plot_raw_modulated('raw_modulated.csv')
