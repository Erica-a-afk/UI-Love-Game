namespace _Members.All._Interface
{
        public interface IJump
        {
                float JumpStrength { get; }
                int MaxJumpCount { get; }
                bool IsGround { get; set; }
                
                void Jump();
                void SetMaxJumpCount(int value);
                void SetCanJump(bool canReset);
                void TryResetJumpCount(bool canReset);
        }
}