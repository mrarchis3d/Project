namespace Project.Shared
{
    /// <summary>
    /// Shared animation states used by both player and enemy animators.
    /// Maps 1-to-1 with the Animator trigger/state names.
    /// </summary>
    public enum CharacterAnimationState
    {
        Idle,
        Walk,
        Run,
        Attack1,
        Attack2,
        Attack3,
        Skill1,
        Skill2,
        Cast,
        Hit,
        Death
    }
}
