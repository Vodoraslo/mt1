function plot_mod_demod(filename)
    % Read the CSV file
    data = dlmread(filename, ',', 1, 0);

    time = data(:, 1);
    modulated = data(:, 2);
    demodulated = data(:, 3);

    % Create figure
    figure('Position', [100, 100, 1200, 600]);

    % Plot modulated signal
    subplot(2,1,1);
    plot(time, modulated, 'r-', 'LineWidth', 1.5);
    title('Modulated Signal', 'FontSize', 14, 'FontWeight', 'bold');
    xlabel('Time (s)', 'FontSize', 12);
    ylabel('Amplitude', 'FontSize', 12);
    grid on;

    % Plot demodulated signal
    subplot(2,1,2);
    plot(time, demodulated, 'g-', 'LineWidth', 1.5);
    title('Demodulated Signal', 'FontSize', 14, 'FontWeight', 'bold');
    xlabel('Time (s)', 'FontSize', 12);
    ylabel('Amplitude', 'FontSize', 12);
    grid on;

    % Save figure
    print('mod_demod.png', '-dpng');
    disp('Figure saved as mod_demod.png');
end

% Usage: plot_mod_demod('mod_demod.csv')
