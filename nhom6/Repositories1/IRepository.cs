using System.Linq.Expressions;

namespace nhom6.Repositories1
{
    public interface IRepository<T> where T : class
    {
        // ========== READ OPERATIONS ==========

        /// <summary>
        /// Lấy tất cả entities
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Lấy entity theo ID
        /// </summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Tìm entities theo điều kiện
        /// </summary>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Lấy entity đầu tiên thỏa điều kiện
        /// </summary>
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Đếm số lượng entities
        /// </summary>
        Task<int> CountAsync();

        /// <summary>
        /// Đếm số lượng entities theo điều kiện
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Kiểm tra entity có tồn tại không
        /// </summary>
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        // ========== WRITE OPERATIONS ==========

        /// <summary>
        /// Thêm entity mới
        /// </summary>
        Task<T> AddAsync(T entity);

        /// <summary>
        /// Thêm nhiều entities
        /// </summary>
        Task AddRangeAsync(IEnumerable<T> entities);

        /// <summary>
        /// Cập nhật entity
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// Xóa entity
        /// </summary>
        void Delete(T entity);

        /// <summary>
        /// Xóa nhiều entities
        /// </summary>
        void DeleteRange(IEnumerable<T> entities);

        // ========== SAVE OPERATIONS ==========

        /// <summary>
        /// Lưu thay đổi vào database
        /// </summary>
        Task<int> SaveChangesAsync();

    }
}
