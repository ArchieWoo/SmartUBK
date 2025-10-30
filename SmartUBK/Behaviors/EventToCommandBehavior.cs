using System.Reflection;
using System.Windows.Input;

namespace SmartUBK.Behaviors
{
    public class EventToCommandBehavior : Behavior<VisualElement>
    {
        private VisualElement? _associatedObject;

        public static readonly BindableProperty EventNameProperty =
          BindableProperty.Create(nameof(EventName), typeof(string), typeof(EventToCommandBehavior), null, propertyChanged: OnEventNameChanged);

        public static readonly BindableProperty CommandProperty =
             BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(EventToCommandBehavior), null, propertyChanged: OnCommandChanged);

        public static readonly BindableProperty CommandParameterProperty =
 BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(EventToCommandBehavior));

        public string EventName
        {
            get => (string)GetValue(EventNameProperty);
            set => SetValue(EventNameProperty, value);
        }

        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public object CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        private EventInfo? _eventInfo;
        private Delegate? _eventHandler;

        protected override void OnAttachedTo(VisualElement bindable)
        {
            base.OnAttachedTo(bindable);
            _associatedObject = bindable;
            
            // 监听 BindingContext 变化
            bindable.BindingContextChanged += OnBindingContextChanged;
            
            System.Diagnostics.Debug.WriteLine($"[Behavior] Attached to {bindable.GetType().Name}");
            RegisterEvent(bindable);
            
            // 如果已经有 BindingContext，尝试更新绑定
            if (bindable.BindingContext != null)
            {
                UpdateBindingContext();
            }
        }

        protected override void OnDetachingFrom(VisualElement bindable)
        {
            bindable.BindingContextChanged -= OnBindingContextChanged;
            DeregisterEvent(bindable);
            _associatedObject = null;
            base.OnDetachingFrom(bindable);
        }

        private void OnBindingContextChanged(object? sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[Behavior] BindingContext changed. New context: {_associatedObject?.BindingContext?.GetType().Name ?? "null"}");
            UpdateBindingContext();
        }

        private void UpdateBindingContext()
        {
            // 继承父元素的 BindingContext
            if (_associatedObject != null)
            {
                BindingContext = _associatedObject.BindingContext;
                
                // 调试输出
                if (Command != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[Behavior] Command is now bound: {Command.GetType().Name}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[Behavior] Command is still NULL after BindingContext update");
                }
            }
        }

        private static void OnEventNameChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is EventToCommandBehavior behavior && behavior._associatedObject != null)
            {
                behavior.DeregisterEvent(behavior._associatedObject);
                behavior.RegisterEvent(behavior._associatedObject);
            }
        }

        private static void OnCommandChanged(BindableObject bindable, object oldValue, object newValue)
        {
            System.Diagnostics.Debug.WriteLine($"[Behavior] Command changed from {oldValue?.GetType().Name ?? "null"} to {newValue?.GetType().Name ?? "null"}");
        }

        private void RegisterEvent(VisualElement element)
        {
            if (string.IsNullOrWhiteSpace(EventName))
            {
                System.Diagnostics.Debug.WriteLine("[Behavior] EventName is empty!");
                return;
            }

            _eventInfo = element.GetType().GetEvent(EventName);
            if (_eventInfo == null)
            {
                System.Diagnostics.Debug.WriteLine($"[Behavior] ERROR: Event '{EventName}' not found on type {element.GetType().Name}");
                throw new ArgumentException($"Event '{EventName}' not found on type {element.GetType().Name}");
            }

            var methodInfo = typeof(EventToCommandBehavior).GetMethod(nameof(OnEvent), BindingFlags.Instance | BindingFlags.NonPublic);
            if (methodInfo != null)
            {
                _eventHandler = Delegate.CreateDelegate(_eventInfo.EventHandlerType!, this, methodInfo);
                _eventInfo.AddEventHandler(element, _eventHandler);
                System.Diagnostics.Debug.WriteLine($"[Behavior] Successfully registered '{EventName}' event on {element.GetType().Name}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[Behavior] ERROR: Could not find OnEvent method!");
            }
        }

        private void DeregisterEvent(VisualElement element)
        {
            if (_eventInfo != null && _eventHandler != null)
            {
                _eventInfo.RemoveEventHandler(element, _eventHandler);
                _eventInfo = null;
                _eventHandler = null;
            }
        }

        private void OnEvent(object? sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[Behavior] Event triggered! Sender: {sender?.GetType().Name}, EventArgs: {e.GetType().Name}");

            object? parameter = CommandParameter;

            // If the event args contain text (like TextChangedEventArgs), use that as parameter
            if (e is TextChangedEventArgs textChangedArgs)
            {
                parameter = textChangedArgs.NewTextValue;
                System.Diagnostics.Debug.WriteLine($"[Behavior] TextChanged detected. NewValue: '{parameter}'");
            }

            if (Command == null)
            {
                System.Diagnostics.Debug.WriteLine("[Behavior] ERROR: Command is NULL! Check if BindingContext is set properly.");
                System.Diagnostics.Debug.WriteLine($"[Behavior] Current BindingContext: {BindingContext?.GetType().Name ?? "null"}");
                System.Diagnostics.Debug.WriteLine($"[Behavior] Associated object BindingContext: {_associatedObject?.BindingContext?.GetType().Name ?? "null"}");
                return;
            }

            // Execute command with the parameter
            if (Command.CanExecute(parameter))
            {
                System.Diagnostics.Debug.WriteLine($"[Behavior] Executing command with parameter: '{parameter}'");
                Command.Execute(parameter);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[Behavior] Command.CanExecute returned FALSE for parameter: '{parameter}'");
            }
        }
    }
}
