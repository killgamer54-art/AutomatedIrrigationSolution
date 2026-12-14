using System.Collections.Concurrent;
using IrrigationScada.Components;

namespace IrrigationScada.Web.Services;

/// <summary>
/// ЛР №12: кеш станів виконавчих механізмів — останній стан для кожної MQTT-теми.
/// Singleton: дані живуть, поки працює застосунок.
/// </summary>
public class ActuatorStateCache
{
    private readonly ConcurrentDictionary<string, ActuatorState> _states = new();

    public void Update(ActuatorState state) => _states[state.Topic] = state;

    public List<ActuatorState> GetAll() => _states.Values.ToList();
}
