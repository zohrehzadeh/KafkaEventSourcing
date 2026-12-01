using CQRS.Core.Infrastracture;
using CQRS.Core.Queries;
using Post.Query.Domain.Entities;

namespace Post.Query.Infrastructure.Dispatchers
{
    public class QueryDispatcher : IQueryDispatcher<PostEntity>
    {
        private readonly Dictionary<Type, Func<BaseQuery, Task<List<PostEntity>>>> _handlers = new();
               
        public void RegisterHandler<TQuery>(Func<TQuery, Task<List<PostEntity>>> handler) where TQuery : BaseQuery
        {
            _handlers[typeof(TQuery)] = async query =>
            {
                var typedQuery = (TQuery)query;
                return await handler(typedQuery);
            };
        }

        public Task<List<PostEntity>> SendAsync<TQuery>(TQuery query) where TQuery : BaseQuery
        {
            if (_handlers.TryGetValue(typeof(TQuery), out var handler))
            {
                return handler(query);
            }
            
            throw new ArgumentNullException(nameof(handler), "No query handler was registered!");
        }
    }
}