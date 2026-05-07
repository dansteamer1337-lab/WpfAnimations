using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media;
using System.Windows.Controls;

namespace WpfAnimations
{
    public partial class MainWindow : Window
    {
        // Для задания 4
        private Storyboard ellipseStoryboard;
        private bool isPaused = false;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация RenderTransform для элементов
            MovingRectangle.RenderTransform = new ScaleTransform();
            TriggerButton.RenderTransform = new ScaleTransform();
            TriggerButton.RenderTransformOrigin = new Point(0.5, 0.5);
        }

        // Задание 1: DoubleAnimation и ColorAnimation
        private void AnimatedButton_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation widthAnimation = new DoubleAnimation();
            widthAnimation.From = AnimatedButton.Width;
            widthAnimation.To = 300;
            widthAnimation.Duration = TimeSpan.FromSeconds(1);
            widthAnimation.AutoReverse = true;
            AnimatedButton.BeginAnimation(Button.WidthProperty, widthAnimation);
        }

        private void AnimateColor_Click(object sender, RoutedEventArgs e)
        {
            // Получаем кисть из ресурсов
            SolidColorBrush brush = (SolidColorBrush)this.Resources["AnimatedBrush"];

            // Создаем анимацию цвета
            ColorAnimation colorAnimation = new ColorAnimation();
            colorAnimation.From = Colors.LightGreen;
            colorAnimation.To = Colors.OrangeRed;
            colorAnimation.Duration = TimeSpan.FromSeconds(0.8);
            colorAnimation.AutoReverse = true;

            // Запускаем анимацию
            brush.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
        }

        // Задание 2: Storyboard
        private void StartStoryboardAnimation(object sender, RoutedEventArgs e)
        {
            Storyboard storyboard = new Storyboard();

            // Анимация движения
            DoubleAnimation moveAnimation = new DoubleAnimation();
            moveAnimation.From = 0;
            moveAnimation.To = 700;
            moveAnimation.Duration = TimeSpan.FromSeconds(3);
            moveAnimation.RepeatBehavior = RepeatBehavior.Forever;
            moveAnimation.AutoReverse = true;
            Storyboard.SetTarget(moveAnimation, MovingRectangle);
            Storyboard.SetTargetProperty(moveAnimation, new PropertyPath("(Canvas.Left)"));
            storyboard.Children.Add(moveAnimation);

            // Анимация пульсации
            DoubleAnimation scaleXAnimation = new DoubleAnimation();
            scaleXAnimation.From = 1;
            scaleXAnimation.To = 1.5;
            scaleXAnimation.Duration = TimeSpan.FromSeconds(0.5);
            scaleXAnimation.RepeatBehavior = RepeatBehavior.Forever;
            scaleXAnimation.AutoReverse = true;

            DoubleAnimation scaleYAnimation = new DoubleAnimation();
            scaleYAnimation.From = 1;
            scaleYAnimation.To = 1.5;
            scaleYAnimation.Duration = TimeSpan.FromSeconds(0.5);
            scaleYAnimation.RepeatBehavior = RepeatBehavior.Forever;
            scaleYAnimation.AutoReverse = true;

            ScaleTransform scaleTransform = new ScaleTransform();
            MovingRectangle.RenderTransform = scaleTransform;

            Storyboard.SetTarget(scaleXAnimation, MovingRectangle);
            Storyboard.SetTargetProperty(scaleXAnimation, new PropertyPath("RenderTransform.ScaleX"));
            Storyboard.SetTarget(scaleYAnimation, MovingRectangle);
            Storyboard.SetTargetProperty(scaleYAnimation, new PropertyPath("RenderTransform.ScaleY"));

            storyboard.Children.Add(scaleXAnimation);
            storyboard.Children.Add(scaleYAnimation);

            storyboard.Begin();
        }

        // Задание 4: Программное управление
        private void StartEllipseAnimation(object sender, RoutedEventArgs e)
        {
            if (ellipseStoryboard != null)
            {
                ellipseStoryboard.Stop();
            }

            ellipseStoryboard = new Storyboard();

            // Анимация по X
            DoubleAnimation ellipseXAnimation = new DoubleAnimation();
            ellipseXAnimation.From = 0;
            ellipseXAnimation.To = 700;
            ellipseXAnimation.Duration = TimeSpan.FromSeconds(4);
            ellipseXAnimation.RepeatBehavior = RepeatBehavior.Forever;
            ellipseXAnimation.AutoReverse = true;
            Storyboard.SetTarget(ellipseXAnimation, MovingEllipse);
            Storyboard.SetTargetProperty(ellipseXAnimation, new PropertyPath("(Canvas.Left)"));
            ellipseStoryboard.Children.Add(ellipseXAnimation);

            // Анимация по Y (сложная траектория)
            DoubleAnimation ellipseYAnimation = new DoubleAnimation();
            ellipseYAnimation.From = 50;
            ellipseYAnimation.To = 300;
            ellipseYAnimation.Duration = TimeSpan.FromSeconds(2);
            ellipseYAnimation.RepeatBehavior = RepeatBehavior.Forever;
            ellipseYAnimation.AutoReverse = true;
            Storyboard.SetTarget(ellipseYAnimation, MovingEllipse);
            Storyboard.SetTargetProperty(ellipseYAnimation, new PropertyPath("(Canvas.Top)"));
            ellipseStoryboard.Children.Add(ellipseYAnimation);

            ellipseStoryboard.Begin();
            isPaused = false;
        }

        private void PauseEllipseAnimation(object sender, RoutedEventArgs e)
        {
            if (ellipseStoryboard != null && !isPaused)
            {
                ellipseStoryboard.Pause();
                isPaused = true;
            }
        }

        private void ResumeEllipseAnimation(object sender, RoutedEventArgs e)
        {
            if (ellipseStoryboard != null && isPaused)
            {
                ellipseStoryboard.Resume();
                isPaused = false;
            }
        }

        private void StopEllipseAnimation(object sender, RoutedEventArgs e)
        {
            if (ellipseStoryboard != null)
            {
                ellipseStoryboard.Stop();
                isPaused = false;
            }
        }

        // Задание 5: KeyFrames
        private void StartKeyFrameAnimation(object sender, RoutedEventArgs e)
        {
            // Анимация для Canvas.Left
            DoubleAnimationUsingKeyFrames leftAnimation = new DoubleAnimationUsingKeyFrames();
            leftAnimation.Duration = TimeSpan.FromSeconds(5);
            leftAnimation.RepeatBehavior = RepeatBehavior.Forever;

            leftAnimation.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(200, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(400, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(2))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(600, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(3))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(700, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(4))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(750, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(5))));

            // Анимация для Canvas.Top
            DoubleAnimationUsingKeyFrames topAnimation = new DoubleAnimationUsingKeyFrames();
            topAnimation.Duration = TimeSpan.FromSeconds(5);
            topAnimation.RepeatBehavior = RepeatBehavior.Forever;

            topAnimation.KeyFrames.Add(new LinearDoubleKeyFrame(50, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(100, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(50, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(2))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(150, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(3))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(50, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(4))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(100, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(5))));

            Storyboard moveStoryboard = new Storyboard();
            Storyboard.SetTarget(leftAnimation, MovingEllipseKeyFrame);
            Storyboard.SetTargetProperty(leftAnimation, new PropertyPath("(Canvas.Left)"));
            Storyboard.SetTarget(topAnimation, MovingEllipseKeyFrame);
            Storyboard.SetTargetProperty(topAnimation, new PropertyPath("(Canvas.Top)"));

            moveStoryboard.Children.Add(leftAnimation);
            moveStoryboard.Children.Add(topAnimation);
            moveStoryboard.Begin();
        }

        private void StartFadeAnimation(object sender, RoutedEventArgs e)
        {
            DoubleAnimationUsingKeyFrames fadeAnimation = new DoubleAnimationUsingKeyFrames();
            fadeAnimation.Duration = TimeSpan.FromSeconds(3);
            fadeAnimation.RepeatBehavior = RepeatBehavior.Forever;
            fadeAnimation.AutoReverse = true;

            fadeAnimation.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0))));
            fadeAnimation.KeyFrames.Add(new LinearDoubleKeyFrame(0.5, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.5))));
            fadeAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1))));
            fadeAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(0.5, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(2))));
            fadeAnimation.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(3))));

            FadingRectangle.BeginAnimation(UIElement.OpacityProperty, fadeAnimation);
        }

        // Задание 6: Сложные эффекты
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (DropDownMenu.Height == 0)
            {
                DoubleAnimation expandAnimation = new DoubleAnimation();
                expandAnimation.From = 0;
                expandAnimation.To = 150;
                expandAnimation.Duration = TimeSpan.FromSeconds(0.3);
                expandAnimation.EasingFunction = new QuadraticEase();
                DropDownMenu.BeginAnimation(Border.HeightProperty, expandAnimation);
            }
            else
            {
                DoubleAnimation collapseAnimation = new DoubleAnimation();
                collapseAnimation.From = 150;
                collapseAnimation.To = 0;
                collapseAnimation.Duration = TimeSpan.FromSeconds(0.2);
                collapseAnimation.EasingFunction = new QuadraticEase();
                DropDownMenu.BeginAnimation(Border.HeightProperty, collapseAnimation);
            }
        }
    }
}