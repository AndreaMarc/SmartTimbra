import React from 'react';
import { Modal } from './Modal';
import styles from './ConfirmDialog.module.css';

/**
 * Reusable confirmation dialog component
 * Use this instead of native alert() and confirm() calls for better UX
 *
 * @param {Object} props - Component properties
 * @param {boolean} props.isOpen - Whether the dialog is visible
 * @param {Function} props.onClose - Callback when dialog is closed or cancelled
 * @param {Function} props.onConfirm - Callback when user confirms the action
 * @param {string} [props.title='Conferma'] - Dialog title
 * @param {string} props.message - Dialog message/question
 * @param {string} [props.confirmText='Conferma'] - Text for confirm button
 * @param {string} [props.cancelText='Annulla'] - Text for cancel button
 * @param {'default'|'danger'|'warning'} [props.variant='default'] - Dialog style variant
 * @param {React.ReactNode} [props.children] - Optional additional content (e.g., input field for reason)
 *
 * @example
 * // Simple confirmation
 * <ConfirmDialog
 *   isOpen={showDialog}
 *   onClose={() => setShowDialog(false)}
 *   onConfirm={handleDelete}
 *   title="Conferma eliminazione"
 *   message="Sei sicuro di voler eliminare questo elemento?"
 *   variant="danger"
 * />
 *
 * @example
 * // With custom input (e.g., for rejection reason)
 * const [reason, setReason] = useState('');
 * <ConfirmDialog
 *   isOpen={showDialog}
 *   onClose={() => setShowDialog(false)}
 *   onConfirm={() => handleReject(reason)}
 *   title="Rifiuta Richiesta"
 *   message="Inserisci il motivo del rifiuto:"
 *   variant="warning"
 * >
 *   <textarea
 *     value={reason}
 *     onChange={(e) => setReason(e.target.value)}
 *     className={styles.textarea}
 *     rows={3}
 *     placeholder="Motivo..."
 *   />
 * </ConfirmDialog>
 */
export function ConfirmDialog({
    isOpen,
    onClose,
    onConfirm,
    title = 'Conferma',
    message,
    confirmText = 'Conferma',
    cancelText = 'Annulla',
    variant = 'default', // default, danger, warning
    children // Optional children for custom content (e.g., input fields)
}) {
    const handleConfirm = () => {
        onConfirm();
        onClose();
    };

    const footer = (
        <>
            <button onClick={onClose} className={styles.cancelButton}>
                {cancelText}
            </button>
            <button
                onClick={handleConfirm}
                className={`${styles.confirmButton} ${styles[variant]}`}
            >
                {confirmText}
            </button>
        </>
    );

    return (
        <Modal
            isOpen={isOpen}
            onClose={onClose}
            title={title}
            footer={footer}
            size="small"
        >
            <p className={styles.message}>{message}</p>
            {/* Render optional children (e.g., input fields for additional data) */}
            {children && <div className={styles.customContent}>{children}</div>}
        </Modal>
    );
}
