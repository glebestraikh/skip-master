using SkipMaster.Professor.Contracts;
using SkipMaster.Professor.Model;
using SkipMaster.Professor.Service;
using SkipMaster.Tests.Fakes;

namespace SkipMaster.Tests;

[Trait("Category", "Core")]
public sealed class ProfessorServiceTests
{
    [Fact]
    public async Task CopyRuleUsesYesterday()
    {
        FakeHistoryClient history = new();
        FakeProfessorRepository repository = new();
        repository.Rules[(1, Subject.LinearAlgebra)] =
            new TeacherRule(QuestionRule.CopyYesterday, Subject.Calculus, Subject.Physics);
        ProfessorService teacher = new(
            new ProfessorOptions { Subject = Subject.LinearAlgebra }, repository,
            history, new FixedSequenceRandom(), TimeProvider.System);

        List<bool> answers = [];
        for (int day = 1; day <= 3; day++)
        {
            history.Answers[(day, Subject.Calculus)] = day != 2;
            AskTeacherResponse answer = await teacher.AskAsync(
                new AskTeacherRequest(1, day, Subject.LinearAlgebra, true), CancellationToken.None);
            answers.Add(answer.Asked);
        }

        Assert.Equal([false, true, false], answers);
        Assert.Equal([(1, Subject.Calculus), (2, Subject.Calculus)], history.Requests);
    }
}
