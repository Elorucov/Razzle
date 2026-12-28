using ELOR.Razzle.Data.Entities;
using ELOR.Razzle.Data.Enums;
using ELOR.Razzle.DTO;
using Riok.Mapperly.Abstractions;

namespace ELOR.Razzle.Mappings
{
    // Maps DB entities to API DTOs via Mapperly
    [Mapper]
    public sealed partial class RazzleMapper
    {
        [MapperIgnoreSource(nameof(Tag.TagNotes))]
        [MapperIgnoreSource(nameof(Tag.TagTasks))]
        public partial TagDTO ToDto(Tag entity);
        public partial List<TagDTO> ToDto(List<Tag> entities);

        [MapperIgnoreSource(nameof(MoneyAccount.CashFlows))]
        [MapperIgnoreSource(nameof(MoneyAccount.InitialBalance))]
        public partial MoneyAccountDTO ToDto(MoneyAccount entity);
        public partial List<MoneyAccountDTO> ToDto(List<MoneyAccount> entities);

        public NoteDTO ToDto(Note entity, bool isCropped = false)
        {
            return new NoteDTO
            {
                Id = entity.Id,
                CreatedAt = entity.CreatedAt,
                Text = entity.Text,
                IsCropped = isCropped,
                TagIds = entity.TagNotes.Select(t => t.TagId).ToList(),
                TaskId = entity.TaskId,
                CashFlow = entity.CashFlow != null && entity.CashFlow.FlowType.HasValue ?
                    ToDto(entity.CashFlow) : null
            };
        }

        public List<NoteDTO> ToDto(List<Note> entities)
        {
            return entities.Select(t => ToDto(t)).ToList();
        }

        public CashFlowDTO ToDto(CashFlow entity)
        {
            return new CashFlowDTO
            {
                FlowType = entity.FlowType.Value,
                Amount = entity.Amount
            };
        }

        public TaskDTO ToDto(TaskEntity entity)
        {
            return new TaskDTO
            {
                Id = entity.Id,
                CreatedAt = entity.CreatedAt,
                Name = entity.Name,
                CompletionNoteId = entity.CompletionNoteId,
                IsCompleted = entity.Flags.HasFlag(TaskFlags.IsCompleted)
            };
        }

        public partial List<TaskDTO> ToDto(List<TaskEntity> entities);
    }
}
