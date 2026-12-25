import { describe, expect, it, vi } from 'vitest';
import { openGift } from './gift';

/**
 * Create test doubles for the gift button, lid and greeting dialog.
 * @param finished The optional promise that signals the end of the animation.
 * @returns The controls needed to run the reveal.
 */
function createControls(finished?: Promise<void>) {
  return {
    gift: { disabled: false, classList: { add: vi.fn(), remove: vi.fn() } },
    lid: { getAnimations: vi.fn(() => (finished ? [{ finished }] : [])) },
    greeting: { open: false, showModal: vi.fn() },
  };
}

/**
 * Verify that a second click cannot interrupt the reveal.
 * @returns A promise that resolves after the simulated lid animation.
 */
async function waitsForAnimation(): Promise<void> {
  // Arrange
  let finishAnimation!: () => void;
  const finished = new Promise<void>((resolve) => {
    finishAnimation = resolve;
  });
  const { gift, lid, greeting } = createControls(finished);

  // Act
  const opening = openGift(gift, lid, greeting);
  await openGift(gift, lid, greeting);

  // Assert
  expect(gift.disabled).toBe(true);
  expect(gift.classList.add).toHaveBeenCalledWith('is-opening');
  expect(greeting.showModal).not.toHaveBeenCalled();
  expect(lid.getAnimations).toHaveBeenCalledTimes(1);

  // Act
  finishAnimation();
  await opening;

  // Assert
  expect(greeting.showModal).toHaveBeenCalledOnce();
  expect(gift.classList.remove).toHaveBeenCalledWith('is-opening');
  expect(gift.disabled).toBe(false);
}

/**
 * Verify that the dialog opens immediately without lid animations.
 * @returns A promise that resolves after the reveal.
 */
async function respectsReducedMotion(): Promise<void> {
  // Arrange
  const { gift, lid, greeting } = createControls();

  // Act
  const opening = openGift(gift, lid, greeting);

  // Assert
  expect(greeting.showModal).toHaveBeenCalledOnce();
  expect(gift.disabled).toBe(false);
  await opening;
}

/**
 * Verify that a cancelled animation still reveals the greeting.
 * @returns A promise that resolves after the cancellation is handled.
 */
async function handlesCancelledAnimation(): Promise<void> {
  // Arrange
  const finished = Promise.reject<void>(new Error('Animation cancelled'));
  const { gift, lid, greeting } = createControls(finished);

  // Act
  await openGift(gift, lid, greeting);

  // Assert
  expect(greeting.showModal).toHaveBeenCalledOnce();
  expect(gift.disabled).toBe(false);
}

/**
 * Verify that activating the gift while the dialog is open has no effect.
 * @returns A promise that resolves after the activation attempt.
 */
async function ignoresOpenDialog(): Promise<void> {
  // Arrange
  const { gift, lid, greeting } = createControls();
  greeting.open = true;

  // Act
  await openGift(gift, lid, greeting);

  // Assert
  expect(lid.getAnimations).not.toHaveBeenCalled();
  expect(greeting.showModal).not.toHaveBeenCalled();
}

describe('openGift', () => {
  it('reveals the greeting only after the lid animation finishes', waitsForAnimation);
  it('opens the greeting immediately when motion is reduced', respectsReducedMotion);
  it('still opens the greeting if the animation is cancelled', handlesCancelledAnimation);
  it('ignores a new activation while the greeting is already open', ignoresOpenDialog);
});
