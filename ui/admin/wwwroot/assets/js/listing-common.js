(function (window, $) {
  if (!$) {
    return;
  }

  function resolveBootstrapApi() {
    return window.bootstrap || (window.mctadmin && window.mctadmin.bootstrap);
  }

  function hideModalWithFallback(modalElement) {
    const bootstrapApi = resolveBootstrapApi();
    if (bootstrapApi && bootstrapApi.Modal) {
      const modalInstance = bootstrapApi.Modal.getInstance(modalElement);
      if (modalInstance) {
        modalInstance.hide();
      }
    }

    modalElement.classList.remove("show");
    modalElement.style.display = "none";
    modalElement.setAttribute("aria-hidden", "true");
    document.body.classList.remove("modal-open");
    $(".modal-backdrop").remove();
  }

  function showModalWithFallback(modalElement) {
    const bootstrapApi = resolveBootstrapApi();
    if (bootstrapApi && bootstrapApi.Modal) {
      const modal = new bootstrapApi.Modal(modalElement);
      modal.show();
      return;
    }

    modalElement.classList.add("show");
    modalElement.style.display = "block";
    modalElement.removeAttribute("aria-hidden");
    document.body.classList.add("modal-open");
    $("body").append('<div class="modal-backdrop fade show"></div>');
  }

  function escapeHtml(value) {
    return $("<div>").text(value == null ? "" : value.toString()).html();
  }

  function getListScope(prefix, sourceElement) {
    const scopeSelector = "[data-list-prefix='" + prefix + "']";

    if (sourceElement) {
      const $scoped = $(sourceElement).closest(scopeSelector);
      if ($scoped.length) {
        return $scoped;
      }
    }

    return $(scopeSelector).first();
  }

  function getSelectedIds(prefix, sourceElement) {
    const $scope = getListScope(prefix, sourceElement);
    if ($scope.length === 0) {
      return [];
    }

    return $scope.find("." + prefix + "-select-row:checked")
      .map(function () { return ($(this).data("item-id") || "").toString(); })
      .get()
      .filter(function (value) { return !!value; });
  }

  function updateBulkDeleteState(prefix, sourceElement) {
    const $scope = getListScope(prefix, sourceElement);
    if ($scope.length === 0) {
      return [];
    }

    const selectedIds = getSelectedIds(prefix, sourceElement);
    const totalRows = $scope.find("." + prefix + "-select-row").length;
    const selectedRows = selectedIds.length;

    $scope.find("#" + prefix + "-select-all").prop("checked", totalRows > 0 && totalRows === selectedRows);

    const $bulkDeleteButton = $scope.find("#" + prefix + "-bulk-delete-btn");
    if ($bulkDeleteButton.length > 0) {
      $bulkDeleteButton.find("[data-selected-count='true']").text(selectedRows);
      $bulkDeleteButton.toggleClass("d-none", selectedRows === 0);
    }

    return selectedIds;
  }

  function bindListInteractions(options) {
    const prefix = options.prefix;
    const state = options.state;
    const refresh = options.refresh;
    const debounceMs = options.debounceMs || 300;
    const sortSelector = options.sortSelector || ("." + prefix + "-sort-link");

    let searchTimer = null;

    $(document).off("input", "#" + prefix + "-search-input").on("input", "#" + prefix + "-search-input", function () {
      const value = $(this).val() || "";
      clearTimeout(searchTimer);
      searchTimer = setTimeout(function () {
        state.search = value;
        state.page = 1;
        refresh();
      }, debounceMs);
    });

    $(document).off("change", "#" + prefix + "-page-size-input").on("change", "#" + prefix + "-page-size-input", function () {
      const value = parseInt($(this).val(), 10);
      if (!Number.isFinite(value)) {
        return;
      }

      state.pageSize = value;
      state.page = 1;
      refresh();
    });

    $(document).off("click", "." + prefix + "-page-link").on("click", "." + prefix + "-page-link", function (event) {
      event.preventDefault();
      const page = parseInt($(this).data("page"), 10);
      if (!Number.isFinite(page) || page < 1) {
        return;
      }

      state.page = page;
      refresh();
    });

    $(document).off("click", sortSelector).on("click", sortSelector, function (event) {
      event.preventDefault();
      const sortValue = ($(this).data("sort") || "").toString();
      state.sort = sortValue;
      state.page = 1;
      refresh();
    });

    $(document).off("change", "#" + prefix + "-select-all").on("change", "#" + prefix + "-select-all", function () {
      const $scope = getListScope(prefix, this);
      const isChecked = $(this).is(":checked");
      $scope.find("." + prefix + "-select-row").prop("checked", isChecked);
      updateBulkDeleteState(prefix, this);
    });

    $(document).off("change", "." + prefix + "-select-row").on("change", "." + prefix + "-select-row", function () {
      updateBulkDeleteState(prefix, this);
    });

    updateBulkDeleteState(prefix);
  }

  function openBulkDeleteConfirm(options) {
    const prefix = options.prefix;
    const count = options.count;
    const onConfirm = options.onConfirm;
    const title = options.title || "Seçili kayıtlar silinsin mi?";
    const description = options.description || "Bu işlem geri alınamaz.";
    const confirmText = options.confirmText || "Evet, Sil";
    const cancelText = options.cancelText || "Vazgeç";
    const safeTitle = escapeHtml(title);
    const safeDescription = escapeHtml(description);
    const safeConfirmText = escapeHtml(confirmText);
    const safeCancelText = escapeHtml(cancelText);

    const modalId = prefix + "-bulk-delete-modal";
    $("#" + modalId).remove();
    $(".modal-backdrop").remove();

    const html = `
<div class="modal modal-blur fade" id="${modalId}" tabindex="-1" aria-hidden="true">
  <div class="modal-dialog modal-sm modal-dialog-centered">
    <div class="modal-content">
      <button type="button" class="btn-close" data-close-bulk-delete-modal="true" aria-label="Kapat"></button>
      <div class="modal-status bg-danger"></div>
      <div class="modal-body text-center py-4">
        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor"
             stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon mb-2 text-danger icon-lg">
          <path d="M12 9v4"></path>
          <path d="M10.363 3.591l-8.106 13.534a1.914 1.914 0 0 0 1.636 2.871h16.214a1.914 1.914 0 0 0 1.636 -2.87l-8.106 -13.536a1.914 1.914 0 0 0 -3.274 0z"></path>
          <path d="M12 16h.01"></path>
        </svg>
        <h3>${safeTitle}</h3>
        <div class="text-secondary">${count} kayıt seçildi. ${safeDescription}</div>
      </div>
      <div class="modal-footer">
        <div class="w-100">
          <div class="row">
            <div class="col">
              <button type="button" class="btn btn-3 w-100" data-close-bulk-delete-modal="true">${safeCancelText}</button>
            </div>
            <div class="col">
              <button type="button" class="btn btn-danger btn-4 w-100" id="${prefix}-confirm-bulk-delete">${safeConfirmText}</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</div>`;

    $("body").append(html);
    const modalElement = document.getElementById(modalId);
    showModalWithFallback(modalElement);

    $(document).off("click", "#" + prefix + "-confirm-bulk-delete").on("click", "#" + prefix + "-confirm-bulk-delete", function () {
      if (typeof onConfirm === "function") {
        onConfirm();
      }

      hideModalWithFallback(modalElement);
      $("#" + modalId).remove();
    });

    $(document).off("click", "[data-close-bulk-delete-modal='true']").on("click", "[data-close-bulk-delete-modal='true']", function () {
      hideModalWithFallback(modalElement);
      $("#" + modalId).remove();
    });
  }

  function openResultModal(options) {
    const type = (options.type || "success").toLowerCase();
    const title = options.title || (type === "success" ? "İşlem Başarılı" : "İşlem Başarısız");
    const message = options.message || "";
    const details = Array.isArray(options.details) ? options.details : [];
    const closeText = options.closeText || "Tamam";
    const onClose = typeof options.onClose === "function" ? options.onClose : null;
    const safeTitle = escapeHtml(title);
    const safeMessage = escapeHtml(message);
    const safeCloseText = escapeHtml(closeText);

    const isSuccess = type === "success";
    const modalId = "result-modal-" + Date.now();
    const statusClass = isSuccess ? "bg-success" : "bg-danger";
    const iconClass = isSuccess ? "text-green" : "text-danger";
    const iconPaths = isSuccess
      ? '<path d="M12 12m-9 0a9 9 0 1 0 18 0a9 9 0 1 0 -18 0"></path><path d="M9 12l2 2l4 -4"></path>'
      : '<path d="M12 9v4"></path><path d="M10.363 3.591l-8.106 13.534a1.914 1.914 0 0 0 1.636 2.871h16.214a1.914 1.914 0 0 0 1.636 -2.87l-8.106 -13.536a1.914 1.914 0 0 0 -3.274 0z"></path><path d="M12 16h.01"></path>';

    const detailHtml = details.length > 0
      ? ('<ul class="text-start mb-0 mt-2">' + details.map(function (detail) { return "<li>" + escapeHtml(detail) + "</li>"; }).join("") + "</ul>")
      : "";

    const html = `
<div class="modal modal-blur fade" id="${modalId}" tabindex="-1" aria-hidden="true">
  <div class="modal-dialog modal-sm modal-dialog-centered">
    <div class="modal-content">
      <button type="button" class="btn-close" data-close-result-modal="true" aria-label="Kapat"></button>
      <div class="modal-status ${statusClass}"></div>
      <div class="modal-body text-center py-4">
        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor"
             stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon mb-2 ${iconClass} icon-lg">
          ${iconPaths}
        </svg>
        <h3>${safeTitle}</h3>
        <div class="text-secondary">${safeMessage}</div>
        ${detailHtml}
      </div>
      <div class="modal-footer">
        <div class="w-100">
          <div class="row">
            <div class="col">
              <button type="button" class="btn btn-primary w-100" data-close-result-modal="true">${safeCloseText}</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</div>`;

    $("body").append(html);
    const modalElement = document.getElementById(modalId);
    showModalWithFallback(modalElement);

    $(document).off("click", "[data-close-result-modal='true']").on("click", "[data-close-result-modal='true']", function () {
      hideModalWithFallback(modalElement);
      $("#" + modalId).remove();
      if (onClose) {
        onClose();
      }
    });
  }

  window.AdminListCommon = {
    bindListInteractions: bindListInteractions,
    getSelectedIds: getSelectedIds,
    updateBulkDeleteState: updateBulkDeleteState,
    openBulkDeleteConfirm: openBulkDeleteConfirm,
    openResultModal: openResultModal
  };

  window.AdminUiFeedback = {
    openResultModal: openResultModal,
    openConfirmModal: openBulkDeleteConfirm
  };
})(window, window.jQuery);
