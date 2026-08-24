namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 범용 상호작용 대상(기획서 Phase 2). NPC 외에 소품·미니게임도 이 인터페이스를 구현한다.
    /// AR Foundation 을 참조하지 않는다(기획서 10.2).
    /// </summary>
    public interface IInteractable
    {
        /// <summary>조준했을 때 화면에 띄울 안내 문구.</summary>
        string InteractPrompt { get; }

        bool CanInteract { get; }

        void Interact(Interactor interactor);
    }
}
