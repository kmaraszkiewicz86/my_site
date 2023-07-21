using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MySiteWebApi.Database.Configurations
{
    public abstract class ModelBuilderHelper<TEntity, TReturnClass>
        where TEntity : class
        where TReturnClass : ModelBuilderHelper<TEntity, TReturnClass>
    {
        protected ModelBuilder _modelBuilder;

        protected IList<TEntity> _entities;

        public ModelBuilderHelper(ModelBuilder modelBuilder)
        {
            _modelBuilder = modelBuilder;
            _entities = new List<TEntity>();
        }

        protected void MapEntities<TChildEntity>(IList<TChildEntity> entities)
            where TChildEntity : class
        {
            _modelBuilder.Entity<TChildEntity>().HasData(entities);
        }

        public void Build()
        {
            _modelBuilder.Entity<TEntity>().HasData(_entities);
        }

        public abstract TReturnClass AddBasicData();
    }
}
