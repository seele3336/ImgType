using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LedCalibrationSW.Mvvm
{
    /// <summary>
    /// 实现INotifyPropertyChanged的基础类，用于ViewModel继承
    /// </summary>
    public class ObservableObject : INotifyPropertyChanged
    {
        // 实现INotifyPropertyChanged接口的事件
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 触发属性变更通知
        /// </summary>
        /// <param name="propertyName">属性名（不填则自动获取调用者属性名）</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            // 触发事件，通知UI属性已变更
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 更新属性值并自动触发通知（简化属性设置逻辑）
        /// </summary>
        /// <typeparam name="T">属性类型</typeparam>
        /// <param name="field">字段引用</param>
        /// <param name="newValue">新值</param>
        /// <param name="propertyName">属性名（自动获取）</param>
        /// <returns>是否更新成功</returns>
        protected bool SetProperty<T>(ref T field, T newValue, [CallerMemberName] string propertyName = null)
        {
            // 检查值是否真的发生了变化
            if (EqualityComparer<T>.Default.Equals(field, newValue))
                return false;

            // 更新字段值
            field = newValue;

            // 触发属性变更通知
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
