function plot_all_signals(filename)
    % Read the CSV file
    data = dlmread(filename, ',', 1, 0);

    time = data(:, 1);
    raw = data(:, 2);
    modulated = data(:, 3);
    demodulated = data(:, 4);

    % Create figure
    figure('Position', [100, 100, 1200, 900]);

    % Plot raw signal
    subplot(3,1,1);
    plot(time, raw, 'b-', 'LineWidth', 1.5);
    title('Raw Signal (Original)', 'FontSize', 14, 'FontWeight', 'bold');
    xlabel('Time (s)', 'FontSize', 12);
    ylabel('Amplitude', 'FontSize', 12);
    grid on;

    % Plot modulated signal
    subplot(3,1,2);
    plot(time, modulated, 'r-', 'LineWidth', 1.5);
    title('Modulated Signal', 'FontSize', 14, 'FontWeight', 'bold');
    xlabel('Time (s)', 'FontSize', 12);
    ylabel('Amplitude', 'FontSize', 12);
    grid on;

    % Plot demodulated signal
    subplot(3,1,3);
    plot(time, demodulated, 'g-', 'LineWidth', 1.5);
    title('Demodulated Signal (Recovered)', 'FontSize', 14, 'FontWeight', 'bold');
    xlabel('Time (s)', 'FontSize', 12);
    ylabel('Amplitude', 'FontSize', 12);
    grid on;

    % Save figure
    print('all_signals.png', '-dpng');
    disp('Figure saved as all_signals.png');
end

% Usage: plot_all_signals('all_signals.csv')
