using System.Linq.Expressions;

namespace FoodApplication.Common.Interfaces;

public interface IBackgroundJobService
{
    void Enqueue(Expression<Action> methodCall);

    void Schedule(Expression<Action> methodCall, TimeSpan delay);

}
