using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading;
using NIM_Plugin.Language;
using System.Collections.Generic;
using System;
using NIM_Plugin.Link;
using NIM_Plugin.Translate;

namespace NIM_Plugin.Core
{
    public enum PluginTag
    {
        ModReader,
        Language,
        Node,
        Translator,
        PipelineUnit,
        UI,
        Utility
    }

    public class PluginApi
    {
        /// <summary>
        /// Displays a specified WPF window on an independent UI thread.
        /// Plugins can call this method to display their own windows without blocking the host application's main UI thread.
        /// </summary>
        public static void ShowWindow(Window Window)
        {
            if (Window == null) return;

            Thread UIThread = new Thread(() =>
            {
                Window.Show();
                Dispatcher.Run();
            });

            UIThread.SetApartmentState(ApartmentState.STA);
            UIThread.IsBackground = true;
            UIThread.Start();
        }

        /// <summary>
        /// Displays a customizable modal prompt with multiple selectable buttons.
        /// Plugins can use this method to display messages and request user input through button selections.
        /// The calling thread will remain blocked until the user selects a button or closes the dialog.
        /// </summary>
        /// <param name="Title">The title displayed at the top of the dialog.</param>
        /// <param name="Message">The message displayed in the dialog.</param>
        /// <param name="Buttons">The selectable button labels.</param>
        /// <returns>The text of the selected button, or null if the dialog is closed without a selection.</returns>
        public static string ShowPrompt(string Title, string Message, params string[] Buttons)
        {
            if (Buttons == null || Buttons.Length == 0) return null;

            Window Dialog = new Window
            {
                Title = Title,
                Width = 440,
                SizeToContent = SizeToContent.Height,
                MinHeight = 180,
                MaxHeight = 600,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
            };

            Border Root = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(32, 32, 32)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(65, 65, 65)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(24)
            };

            StackPanel Layout = new StackPanel();

            // Header
            TextBlock Header = new TextBlock
            {
                Text = Title,
                FontSize = 19,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(247, 241, 186)),
                Margin = new Thickness(0, 0, 0, 18)
            };

            Layout.Children.Add(Header);

            // Message
            TextBlock Content = new TextBlock
            {
                Text = Message,
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(210, 210, 210)),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 23,
                Margin = new Thickness(0, 0, 0, 28)
            };

            Layout.Children.Add(Content);

            // Buttons
            WrapPanel ButtonPanel = new WrapPanel
            {
                HorizontalAlignment = HorizontalAlignment.Right
            };

            string Result = null;

            foreach (string ButtonName in Buttons)
            {
                Button Button = new Button
                {
                    Content = ButtonName,
                    MinWidth = 85,
                    Height = 34,
                    Padding = new Thickness(14, 0, 14, 0),
                    Margin = new Thickness(8, 0, 0, 0),
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(32, 32, 32)),
                    Background = new SolidColorBrush(Color.FromRgb(247, 241, 186)),
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };

                Button.Template = CreateButtonTemplate();

                Button.Click += (S, E) =>
                {
                    Result = ButtonName;
                    Dialog.DialogResult = true;
                };

                ButtonPanel.Children.Add(Button);
            }

            Layout.Children.Add(ButtonPanel);

            Root.Child = Layout;
            Dialog.Content = Root;

            Dialog.ShowDialog();

            return Result;
        }
        private static ControlTemplate CreateButtonTemplate()
        {
            FrameworkElementFactory BorderFactory = new FrameworkElementFactory(typeof(Border));

            BorderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));
            BorderFactory.SetValue(Border.BackgroundProperty,
                new TemplateBindingExtension(Button.BackgroundProperty));

            FrameworkElementFactory Content = new FrameworkElementFactory(typeof(ContentPresenter));
            Content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            Content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

            BorderFactory.AppendChild(Content);

            return new ControlTemplate(typeof(Button))
            {
                VisualTree = BorderFactory
            };
        }

        #region Engine Call
        public delegate I_Language FindLanguageByNameDelegate(string Name);
        public static FindLanguageByNameDelegate FindLanguageByNameHandler;
        #endregion

        public static I_Language FindLanguageByName(string Name)
        {
            return FindLanguageByNameHandler?.Invoke(Name);
        }

        private static readonly Dictionary<string, Func<object[], string>> Methods =
        new Dictionary<string, Func<object[], string>>();

        public static void RegisterMethod(string Name, Func<object[], string> Method)
        {
            if (!string.IsNullOrEmpty(Name) && Method != null)
                Methods[Name] = Method;
        }

        #region Engine Call

        /// <summary>
        /// Reserved for NIM Engine internal use. Plugins must not call this method.
        /// </summary>
        public static string InvokeMethod(string Name, object[] Parameters)
        {
            if (Methods.TryGetValue(Name, out Func<object[], string> Method))
                return Method.Invoke(Parameters);

            return null;
        }
        #endregion

        #region Engine Call
        public delegate object FindDefaultLinkDelegate();
        public static FindDefaultLinkDelegate FindDefaultLinkHandler;
        #endregion

        public static I_LinkProvider<string, I_P_String> RequestDefaultLink()
        {
            return (I_LinkProvider<string, I_P_String>)FindDefaultLinkHandler?.Invoke();
        }

        #region Engine Call
        public delegate object CreateStringDelegate(string String, uint Type, string RangeID);
        public static CreateStringDelegate CreatePStringHandler;
        #endregion
        public static object CreatePString(string String, uint Type, string RangeID="")
        {
            return CreatePStringHandler?.Invoke(String, Type, RangeID) as I_P_String;
        }
    }
}
