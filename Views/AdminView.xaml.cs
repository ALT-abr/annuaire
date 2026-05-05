using appWPF.ViewModels;
using appWPF.Models;
using System.Windows;
using System.Windows.Controls;

namespace appWPF.Views;

public partial class AdminView : UserControl
{
    public AdminView()
    {
        InitializeComponent();
    }

    private void AdminPasswordBox_OnPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is AdminViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.AdminPassword = passwordBox.Password;
        }
    }

    private void AnnuaireButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
    {
        NavigateToAnnuaire();
    }

    private void LogoutButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is AdminViewModel viewModel && viewModel.LogoutCommand.CanExecute(null))
        {
            viewModel.LogoutCommand.Execute(null);
        }

        AdminPasswordBox.Clear();
        NavigateToAnnuaire();
    }

    private void AddSalarieButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is not AdminViewModel viewModel || !viewModel.IsAdminAuthenticated)
        {
            return;
        }

        var nomBox = CreateTextBox();
        var prenomBox = CreateTextBox();
        var emailBox = CreateTextBox();
        var telephoneBox = CreateTextBox();
        var fonctionBox = CreateTextBox();
        var serviceBox = new ComboBox
        {
            MinHeight = 30,
            ItemsSource = viewModel.Services,
            DisplayMemberPath = "Nom",
            SelectedItem = viewModel.Services.FirstOrDefault()
        };
        var siteBox = new ComboBox
        {
            MinHeight = 30,
            ItemsSource = viewModel.Sites,
            DisplayMemberPath = "Nom",
            SelectedItem = viewModel.Sites.FirstOrDefault()
        };

        var form = new Grid { Margin = new Thickness(16) };
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        AddFormRow(form, 0, "Nom", nomBox);
        AddFormRow(form, 1, "Prenom", prenomBox);
        AddFormRow(form, 2, "Email", emailBox);
        AddFormRow(form, 3, "Telephone", telephoneBox);
        AddFormRow(form, 4, "Fonction", fonctionBox);
        AddFormRow(form, 5, "Service", serviceBox);
        AddFormRow(form, 6, "Site", siteBox);

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 14, 0, 0)
        };
        var cancelButton = new Button { Content = "Annuler", Width = 90, Margin = new Thickness(0, 0, 8, 0) };
        var saveButton = new Button { Content = "Enregistrer", Width = 110 };
        buttons.Children.Add(cancelButton);
        buttons.Children.Add(saveButton);

        form.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(buttons, 7);
        Grid.SetColumn(buttons, 1);
        form.Children.Add(buttons);

        var dialog = new Window
        {
            Title = "Ajouter un salarie",
            Content = form,
            Owner = Window.GetWindow(this),
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            SizeToContent = SizeToContent.WidthAndHeight,
            MinWidth = 420
        };

        cancelButton.Click += (_, _) => dialog.Close();
        saveButton.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(nomBox.Text) || string.IsNullOrWhiteSpace(prenomBox.Text))
            {
                MessageBox.Show(dialog, "Le nom et le prenom sont obligatoires.", "Formulaire incomplet");
                return;
            }

            var salarie = new Salarie
            {
                Nom = nomBox.Text.Trim(),
                Prenom = prenomBox.Text.Trim(),
                Email = emailBox.Text.Trim(),
                Telephone = telephoneBox.Text.Trim(),
                Fonction = fonctionBox.Text.Trim(),
                Service = serviceBox.SelectedItem as Service,
                Site = siteBox.SelectedItem as Site
            };

            viewModel.AddSalarieFromForm(salarie);
            dialog.Close();
        };

        dialog.ShowDialog();
    }

    private static TextBox CreateTextBox()
    {
        return new TextBox
        {
            MinHeight = 30,
            MinWidth = 260,
            VerticalContentAlignment = VerticalAlignment.Center
        };
    }

    private static void AddFormRow(Grid form, int row, string label, Control input)
    {
        form.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var textBlock = new TextBlock
        {
            Text = label,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 12, 8)
        };
        input.Margin = new Thickness(0, 0, 0, 8);

        Grid.SetRow(textBlock, row);
        Grid.SetColumn(textBlock, 0);
        Grid.SetRow(input, row);
        Grid.SetColumn(input, 1);

        form.Children.Add(textBlock);
        form.Children.Add(input);
    }

    private void NavigateToAnnuaire()
    {
        var parent = Parent;
        while (parent is not null and not TabControl)
        {
            parent = LogicalTreeHelper.GetParent(parent);
        }

        if (parent is TabControl tabControl)
        {
            tabControl.SelectedIndex = 0;
        }
    }
}
