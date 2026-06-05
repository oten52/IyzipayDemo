namespace Iyzipay.WinFormsDemo.Helpers;

// Builds a consistent tab layout: description, inputs, execute button and response area
public sealed class ScenarioTabContext
{
    public TabPage TabPage { get; init; } = null!;
    public Panel InputPanel { get; init; } = null!;
    public RichTextBox ResponseBox { get; init; } = null!;
    public Button ExecuteButton { get; init; } = null!;
}

public static class ScenarioTabBuilder
{
    public static ScenarioTabContext Create(string title, string description)
    {
        var tab = new TabPage(title) { Padding = new Padding(8) };

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0)
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        var descPanel = new Panel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 0, 0, 8) };
        var descLabel = new Label
        {
            Text = description,
            Dock = DockStyle.Fill,
            AutoSize = true,
            MaximumSize = new Size(900, 0),
            ForeColor = Color.DarkSlateGray,
            Font = new Font("Segoe UI", 9F)
        };
        descPanel.Controls.Add(descLabel);

        var inputPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(10)
        };

        var bottomPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        bottomPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        bottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var executeButton = new Button
        {
            Text = "API Istegini Gonder",
            AutoSize = true,
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(12, 6, 12, 6),
            Margin = new Padding(0, 0, 0, 8),
            Cursor = Cursors.Hand
        };
        executeButton.FlatAppearance.BorderSize = 0;

        var responseBox = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new Font("Consolas", 9F),
            BackColor = Color.FromArgb(30, 30, 30),
            ForeColor = Color.LightGreen,
            BorderStyle = BorderStyle.None
        };

        bottomPanel.Controls.Add(executeButton, 0, 0);
        bottomPanel.Controls.Add(responseBox, 0, 1);

        root.Controls.Add(descPanel, 0, 0);
        root.Controls.Add(inputPanel, 0, 1);
        root.Controls.Add(bottomPanel, 0, 2);
        tab.Controls.Add(root);

        return new ScenarioTabContext
        {
            TabPage = tab,
            InputPanel = inputPanel,
            ResponseBox = responseBox,
            ExecuteButton = executeButton
        };
    }

    // Adds a labeled text field to the scenario input panel
    public static TextBox AddField(Panel panel, string label, string defaultValue, ref int y, int width = 320)
    {
        var lbl = new Label
        {
            Text = label,
            Location = new Point(0, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        panel.Controls.Add(lbl);
        y += 22;

        var txt = new TextBox
        {
            Text = defaultValue,
            Location = new Point(0, y),
            Width = width
        };
        panel.Controls.Add(txt);
        y += 32;
        return txt;
    }

    // Adds a multiline text field for HTML or long content
    public static TextBox AddMultilineField(Panel panel, string label, string defaultValue, ref int y, int height = 80)
    {
        var lbl = new Label
        {
            Text = label,
            Location = new Point(0, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        panel.Controls.Add(lbl);
        y += 22;

        var txt = new TextBox
        {
            Text = defaultValue,
            Location = new Point(0, y),
            Width = 500,
            Height = height,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };
        panel.Controls.Add(txt);
        y += height + 10;
        return txt;
    }
}
