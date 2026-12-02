using UnityEngine;
using Oculus.Interaction;
using Aya.UNES;

public class NESLoader : MonoBehaviour
{
    public UNESBehaviour nesBehaviour;
    public SnapInteractable cartridgeSlot;

    [Tooltip("Optional: ROM to boot at startup if no cartridge is inserted yet")]
    public TextAsset defaultRom;

    private NESCartridge _currentCartridge;

    void Start()
    {
        if (defaultRom != null)
        {
            nesBehaviour.Boot(defaultRom.bytes);
        }
    }

    void Update()
    {
        if (cartridgeSlot == null) return;

        // Check if a cartridge is currently snapped into the slot
        NESCartridge inserted = null;
        foreach (var interactor in cartridgeSlot.SelectingInteractors)
        {
            inserted = interactor.GetComponentInParent<NESCartridge>();
            if (inserted != null) break;
        }

        // Only trigger Boot or Eject when the inserted cartridge changes
        if (inserted != _currentCartridge)
        {
            _currentCartridge = inserted;

            if (_currentCartridge != null && _currentCartridge.romFile != null)
            {
                nesBehaviour.Boot(_currentCartridge.romFile.bytes);
                Debug.Log("Booted cartridge: " + _currentCartridge.romFile.name);
            }
            else
            {
                nesBehaviour.Eject();
                Debug.Log("Cartridge removed.");
            }
        }
    }
}