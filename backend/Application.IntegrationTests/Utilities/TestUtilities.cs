namespace Application.IntegrationTests.Utilities;

public static class TestUtilities
{
    public static void AssertCollectionsEqual<T>(IList<T> expectedList, IList<T> actualList)
    {
        Assert.Equal(expectedList.Count, actualList.Count);

        for (var i = 0; i < expectedList.Count; i++)
        {
            AssertObjectsEqual(expectedList[i], actualList[i]);
        }
    }
    
    public static void AssertCollectionsEqual<TEntity, TDto>(IList<TEntity> expectedList, IList<TDto> actualList)
    {
        Assert.Equal(expectedList.Count, actualList.Count);

        for (var i = 0; i < expectedList.Count; i++)
        {
            AssertEntityMatchesDto(expectedList[i], actualList[i]);
        }
    }
    
    public static void AssertEntityMatchesDto<TEntity, TDto>(TEntity entity, TDto dto)
    {
        var entityType = typeof(TEntity);
        var dtoType = typeof(TDto);

        var dtoProperties = dtoType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        foreach (var dtoProp in dtoProperties)
        {
            var entityProp = entityType.GetProperty(dtoProp.Name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (entityProp == null) continue;

            var dtoValue = dtoProp.GetValue(dto);
            var entityValue = entityProp.GetValue(entity);

            Assert.Equal(entityValue, dtoValue);
        }
    }
    
    private static void AssertObjectsEqual<T>(T expected, T actual)
    {
        var type = typeof(T);
        var properties = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        foreach (var prop in properties)
        {
            var expectedValue = prop.GetValue(expected);
            var actualValue = prop.GetValue(actual);

            Assert.Equal(expectedValue, actualValue);
        }
    }
}