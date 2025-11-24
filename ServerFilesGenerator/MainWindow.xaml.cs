using ServerFilesGenerator.FileFormats.Pak;
using ServerFilesGenerator.Generators;
using ServerFilesGenerator.Models.Client.Items;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ServerFilesGenerator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ITemplateGenerator generator = null;
        public MainWindow()
        {
            InitializeComponent();
            DirManager.LoadFolder += FolderLoader;
        }
        private async void btnOpenFolder_ClickAsync(object sender, RoutedEventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                System.Windows.Forms.DialogResult result = fbd.ShowDialog();

                if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    await Task.Run(() =>
                    {
                        DataManager.DirManager = new DirManager(fbd.SelectedPath, "L10N/ENG/Data", "Data/Items", "Data/Npcs", "Data/skills", "Data/World");
                        DataManager.Initialize();

                    });
                    this.Title = fbd.SelectedPath;
                    ScanFiles();
                }
            }
        }
        void ScanFiles()
        {
            if (Directory.Exists(DataManager.DirManager.GetFullLocalPath(@"Data\Items")))
            {
                btItemsGen.Visibility = Visibility.Visible;
            }
            if (Directory.Exists(DataManager.DirManager.GetFullLocalPath(@"Data\Npcs")))
            {
                btTribeGen.Visibility = Visibility.Visible;
            }
            if (Directory.Exists(DataManager.DirManager.GetFullLocalPath(@"Data\skills")))
            {
                btSkillsGen.Visibility = Visibility.Visible;
            }
            if (Directory.Exists(DataManager.DirManager.GetFullLocalPath(@"Data\World")))
            {
                btWorldsGen.Visibility = Visibility.Visible;
            }
        }
        void FolderLoader(float prec, string status)
        {
            Dispatcher.Invoke(() =>
            {
                pbLoading.Value = prec;
                this.Title = status;
            });
        }

        private async void btItemsGen_Click(object sender, RoutedEventArgs e)
        {
            DisableButton(sender);
            await Task.Run(() =>
            {
                generator = new ItemsTemplatsGenerator();
                generator.GeneralTemplateFiles("./");
                generator = null;
            });
            EnabledButton(sender);

        }
        void DisableButton(object except)
        {
            if(btItemsGen != except)
            {
                btItemsGen.IsEnabled = false;
            }
            if (btTribeGen != except)
            {
                btTribeGen.IsEnabled = false;
            }
            if (btSkillsGen != except)
            {
                btSkillsGen.IsEnabled = false;
            }
            if (btWorldsGen != except)
            {
                btWorldsGen.IsEnabled = false;
            }
        }
        void EnabledButton(object except)
        {
            if (btItemsGen != except)
            {
                btItemsGen.IsEnabled = true;
            }
            if (btTribeGen != except)
            {
                btTribeGen.IsEnabled = true;
            }
            if (btSkillsGen != except)
            {
                btSkillsGen.IsEnabled = true;
            }
            if (btWorldsGen != except)
            {
                btWorldsGen.IsEnabled = true;
            }
        }

        private async void btTribeGen_Click(object sender, RoutedEventArgs e)
        {
            DisableButton(sender);
            await Task.Run(() =>
            {
                generator = new TribeTemplateGenerator();
                generator.GeneralTemplateFiles("./");
                generator = null;
            });
            EnabledButton(sender);
        }
    }
}
