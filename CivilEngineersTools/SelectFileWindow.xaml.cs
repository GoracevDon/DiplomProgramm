using System;
using System.Collections.Generic;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class SelectFileWindow : Window
    {
        public Файл SelectedFile { get; private set; }
        private List<Файл> _files;

        public SelectFileWindow(List<Файл> files)
        {
            InitializeComponent();
            _files = files;
            lstFiles.ItemsSource = _files;
        }

        private void LstFiles_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            SelectedFile = lstFiles.SelectedItem as Файл;
            btnOk.IsEnabled = SelectedFile != null;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }
    }
}