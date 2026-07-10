namespace BookLibrary.API.Services
{
    public abstract class TemplateAddService<TAddDTO, TModel, TResultDTO>
    {
        //definimos el template
        //define el orden de los pasos a seguir para crear una entidad, pero deja la implementación de cada paso a las clases derivadas

        public async Task<TResultDTO> AddAsync(TAddDTO dto)
        {
            var model = await GetExternalDataAsync(dto);  // trae los datos REALES del servidor, ya como TModel
            var result = await SaveAsync(model);
            return MapToResultDTO(result);
        }

        protected abstract Task<TModel> GetExternalDataAsync(TAddDTO dto);
        protected abstract Task<TModel> SaveAsync(TModel model);
        protected abstract TResultDTO MapToResultDTO(TModel model);
    }
}
